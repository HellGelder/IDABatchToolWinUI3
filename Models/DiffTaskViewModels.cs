using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;

namespace IDABatchToolWinUI.Models;

/// <summary>
/// Элемент дерева сопоставленных пар (вкладка «Бинарное сравнение»).
/// Единая модель для узлов-папок и листьев-пар: у папки галка скрыта,
/// у листа - CheckBox (TwoWay на выбор пары). Шаблон дерева один,
/// видимость элементов определяется IsFolder.
/// </summary>
public sealed class PairTreeNodeViewModel : INotifyPropertyChanged
{
    public PairTreeNodeViewModel(string name, PairRowViewModel? row, string sizeText = "", string toolTip = "")
    {
        Name = name;
        Row = row;
        SizeText = sizeText;
        ToolTip = toolTip;
        if (row != null)
        {
            // «Выбрать всё» меняет IsSelected у модели пары - пробрасываем
            // в узел, иначе галки листьев не перерисуются.
            row.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(PairRowViewModel.IsSelected))
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            };
        }
    }

    public bool IsFolder => Row == null;
    public string Name { get; }
    public PairRowViewModel? Row { get; }
    public string SizeText { get; }
    public string ToolTip { get; }

    /// <summary>Папки выделяются полужирным, листья - обычным шрифтом
    /// (FontWeights в проекции нет - собираем структуру напрямую: 600 = SemiBold).</summary>
    public Windows.UI.Text.FontWeight NodeWeight => new()
    {
        Weight = (ushort)(IsFolder ? 600 : 400),
    };

    public Visibility LeafVisibility => Row == null ? Visibility.Collapsed : Visibility.Visible;

    public bool IsSelected
    {
        get => Row?.IsSelected ?? false;
        set { if (Row != null) Row.IsSelected = value; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// Строка встроенного мини-диспетчера задач сравнения (вкладка «Бинарное сравнение»).
/// Обновляется на месте (INPC). ItemsSource привязан один раз к постоянной
/// ObservableCollection, состав/порядок «активные наверх» применяются точечными
/// Remove/Insert (ObservableListSync): переустановка ItemsSource на каждый
/// переход статуса пересоздавала все контейнеры таблицы - гигабайты на прогонах
/// из сотен пар (репродукция владельца 2026-12-07).
/// </summary>
public sealed class DiffTaskRowViewModel : INotifyPropertyChanged
{
    public DiffTaskRowViewModel(PairRowViewModel src)
    {
        Src = src;
        Key = src.RelKey;
        FileName = src.RelKey;
        ToolTip = src.ToolTip;
    }

    /// <summary>Модель пары из скана - источник выбора (галки дерева).</summary>
    public PairRowViewModel Src { get; }
    /// <summary>Ключ строки - относительный путь пары.</summary>
    public string Key { get; }
    public string FileName { get; }
    public string ToolTip { get; }

    private string _stage = "-";
    /// <summary>Текущий этап пары: BinDiff / Diaphora / Пост-анализ / Доанализ…</summary>
    public string Stage { get => _stage; set => Set(ref _stage, value); }

    private string _pid = "-";
    public string Pid { get => _pid; private set => Set(ref _pid, value); }

    private string _cpu = "-";
    public string Cpu { get => _cpu; set => Set(ref _cpu, value); }

    private string _memory = "-";
    public string Memory { get => _memory; set => Set(ref _memory, value); }

    private string _osThreads = "-";
    public string OsThreads { get => _osThreads; set => Set(ref _osThreads, value); }

    private string _startedAt = "-";
    public string StartedAt { get => _startedAt; set => Set(ref _startedAt, value); }

    private string _bindiffRaw = "waiting";
    /// <summary>Сырой статус BinDiff: waiting | analysis | done | error | not_selected | no_analysis | identical | cancelled.</summary>
    public string BindiffRaw
    {
        get => _bindiffRaw;
        set { if (Set(ref _bindiffRaw, value)) OnPropertyChanged(nameof(BindiffDisplay)); }
    }

    private string _diaphoraRaw = "waiting";
    /// <summary>Сырой статус Diaphora; во время работы сюда приходит и пульсный текст
    /// («экспорт 12 мин, функций …» / «диф 5 мин, совпало …») - он показывается как есть.</summary>
    public string DiaphoraRaw
    {
        get => _diaphoraRaw;
        set { if (Set(ref _diaphoraRaw, value)) OnPropertyChanged(nameof(DiaphoraDisplay)); }
    }

    public string BindiffDisplay => StatusDisplay(_bindiffRaw);
    public string DiaphoraDisplay => StatusDisplay(_diaphoraRaw);

    public void ApplyEngineStatus(string engine, string status)
    {
        if (engine == "bindiff") BindiffRaw = status;
        else DiaphoraRaw = status;
    }

    /// <summary>Процесс пары запущен: PID, этап, время старта; база CPU% сбрасывается.</summary>
    public void MarkProcessStarted(int pid, string stage)
    {
        _pidValue = pid;
        Pid = pid > 0 ? pid.ToString() : "-";
        if (!string.IsNullOrEmpty(stage)) Stage = stage;
        StartedAt = pid > 0 ? DateTime.Now.ToString("HH:mm:ss") : "-";
        LastCpuTime = null;
    }

    /// <summary>Прогон прерван (отмена/ошибка): активные статусы переводятся в «отменён».</summary>
    public void MarkInterrupted()
    {
        if (!IsActive) return;
        if (_bindiffRaw == "analysis") BindiffRaw = "cancelled";
        if (_diaphoraRaw == "analysis" || IsPulseText(_diaphoraRaw)) DiaphoraRaw = "cancelled";
    }

    /// <summary>Сброс строки перед новым прогоном: PID, этап, время старта и снимки
    /// процессов обнуляются; статусы выставляет страница по выбору и движку.</summary>
    public void ResetForRun()
    {
        _pidValue = 0;
        Pid = "-";
        StartedAt = "-";
        Stage = "-";
        LastCpuTime = null;
        ClearRuntimeStats();
    }

    /// <summary>Пара сейчас обрабатывается: статус «анализ» у любого движка либо
    /// пульсный текст Diaphora (он приходит вместо статуса, пока процесс жив).</summary>
    public bool IsActive =>
        _bindiffRaw == "analysis" ||
        _diaphoraRaw == "analysis" ||
        IsPulseText(_diaphoraRaw);

    /// <summary>Пульсный текст отличается от статусов-ключей: он всегда содержит
    /// « мин,» (формат пульса DiffProcessRunner: «экспорт N мин, …» / «диф N мин, …»).</summary>
    private static bool IsPulseText(string status) => status.Contains(" мин,", StringComparison.Ordinal);

    private static string StatusDisplay(string key) => key switch
    {
        "waiting" => "ожидает",
        "analysis" => "анализ",
        "done" => "завершён",
        "error" => "ошибка",
        "not_selected" => "не выбран",
        "no_analysis" => "без анализа",
        "identical" => "идентичен",
        "cancelled" => "отменён",
        _ => key, // пульсные тексты и статусы фаз («Экспорт из БД») показываются как есть
    };

    // ── Опрос живого процесса (страница, таймер 500 мс) ──
    internal int PidValue => _pidValue;
    internal TimeSpan? LastCpuTime;
    internal DateTime LastCpuStamp;

    private int _pidValue;

    public void ApplyRuntimeStats(string cpu, string memory, string osThreads)
    {
        Cpu = cpu;
        Memory = memory;
        OsThreads = osThreads;
    }

    public void ClearRuntimeStats()
    {
        Cpu = "-";
        Memory = "-";
        OsThreads = "-";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    private bool Set(ref string field, string value, [CallerMemberName] string? name = null)
    {
        if (field == value) return false;
        field = value;
        OnPropertyChanged(name);
        return true;
    }
}
