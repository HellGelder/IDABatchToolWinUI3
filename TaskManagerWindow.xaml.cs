using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using IDABatchToolWinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace IDABatchToolWinUI;

/// <summary>
/// Строка таблицы диспетчера. Вместо пересоздания записей на каждый опрос -
/// обновляемая на месте модель с INPC: окно дважды в секунду обновляет
/// существующие строки, ItemsSource пересобирается только когда меняется
/// состав строк или их статусы (иначе WinUI пересоздаёт все контейнеры
/// таблицы на каждый тик - на сотнях файлов окно растягивало память
/// процесса до гигабайт).
/// </summary>
public sealed class TaskRowViewModel : INotifyPropertyChanged
{
    public TaskRowViewModel(MonitorEntry entry)
    {
        Key = entry.Key;
        FileName = entry.FileName;
        Apply(entry);
    }

    /// <summary>Ключ записи монитора (полный путь файла) - для сопоставления.</summary>
    public string Key { get; }
    public string FileName { get; }

    private string _pid = "-";
    public string Pid { get => _pid; private set => Set(ref _pid, value); }
    private string _status = "-";
    public string Status { get => _status; private set => Set(ref _status, value); }
    private string _phase = "-";
    public string Phase { get => _phase; private set => Set(ref _phase, value); }
    private string _cpu = "-";
    public string Cpu { get => _cpu; private set => Set(ref _cpu, value); }
    private string _memory = "-";
    public string Memory { get => _memory; private set => Set(ref _memory, value); }
    private string _osThreads = "-";
    public string OsThreads { get => _osThreads; private set => Set(ref _osThreads, value); }
    private string _startedAt = "-";
    public string StartedAt { get => _startedAt; private set => Set(ref _startedAt, value); }
    private string _pulse = "-";
    public string Pulse { get => _pulse; private set => Set(ref _pulse, value); }

    /// <summary>Перенос значений записи монитора в строку.</summary>
    public void Apply(MonitorEntry e)
    {
        Pid = e.Pid > 0 ? e.Pid.ToString() : "-";
        Status = StatusText(e.Status);
        Phase = PhaseText(e.Phase);
        Cpu = e.CpuTime;
        Memory = e.MemoryMb;
        OsThreads = e.OsThreads;
        StartedAt = e.StartedAt?.ToString("HH:mm:ss") ?? "-";
        Pulse = string.IsNullOrEmpty(e.Pulse) ? "-" : e.Pulse;
    }

    // Текстовые подписи статусов/фаз - UI-слой: сервис знает только enum.
    public static string StatusText(MonitorFileStatus s) => s switch
    {
        MonitorFileStatus.Pending => "В ожидании",
        MonitorFileStatus.Running => "Анализируется",
        MonitorFileStatus.Done => "Завершён",
        MonitorFileStatus.Failed => "Завершён (ошибка)",
        MonitorFileStatus.Cancelled => "Отменён",
        _ => "-",
    };

    public static string PhaseText(string phase) => phase switch
    {
        "analysis" => "Анализ",
        "export" => "Экспорт",
        _ => "-",
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set(ref string field, string value, [CallerMemberName] string? name = null)
    {
        if (field == value) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name!));
    }
}

/// <summary>Карточка рабочего потока над таблицей: занятый слот показывает файл.</summary>
public sealed class TaskThreadCard
{
    public string Title { get; init; } = "";
    public string FileName { get; init; } = "";
    public bool IsBusy { get; init; }

    public Visibility BusyVisibility => IsBusy ? Visibility.Visible : Visibility.Collapsed;
    public Visibility FreeVisibility => IsBusy ? Visibility.Collapsed : Visibility.Visible;

    public Brush? CardBorder
    {
        get
        {
            var key = IsBusy ? "AccentFillColorDefaultBrush" : "DividerStrokeColorDefaultBrush";
            return Application.Current.Resources.TryGetValue(key, out var value) ? value as Brush : null;
        }
    }
}

/// <summary>
/// Окно «мини-диспетчер задач» анализа: по каждому файлу очереди - PID процесса idat.exe,
/// рабочий поток приложения и снимок состояния процесса (CPU, память, потоки ОС).
/// Данные состояния берутся из AnalysisMonitor (заполняется страницей анализа),
/// системные показатели опрашиваются таймером раз в секунду.
/// ItemsSource привязан один раз к _rowsView; состав/порядок («анализируемые сверху»)
/// синхронизируются точечными Remove/Insert - переустановка ItemsSource на каждый
/// переход статуса пересоздавала ВСЕ контейнеры таблицы (гигабайты на больших
/// очередях). Строки-VM переиспользуются по ключу, снимки процессов и пульсы
/// обновляются в существующие строки.
/// </summary>
public sealed partial class TaskManagerWindow : Window
{
    private readonly Microsoft.UI.Dispatching.DispatcherQueueTimer _timer;
    private readonly System.Collections.ObjectModel.ObservableCollection<TaskRowViewModel> _rowsView = new();
    private readonly Dictionary<string, TaskRowViewModel> _rowsByKey = new();
    private string _lastCardsSignature = "";
    private bool _closed;
    private bool _refreshScheduled;

    public TaskManagerWindow()
    {
        InitializeComponent();

        // Постоянная привязка ItemsSource (см. комментарий у полей)
        RowsList.ItemsSource = _rowsView;

        AppWindow.Resize(new Windows.Graphics.SizeInt32(1080, 640));
        // Окно создаётся после смены темы - сразу получает актуальную и
        // подписывается на дальнейшие переключения (ThemeHelper.Apply).
        ThemeHelper.Register(this);

        // Опрос дважды в секунду: таблица должна успевать за событиями воркера,
        // секундный шаг оставлял последнюю строку отстающей на глаз.
        _timer = DispatcherQueue.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(500);
        _timer.Tick += (_, _) => Refresh();

        // События монитора: обновление не ждёт тика таймера, а конец сессии
        // гарантирует финальный пересчёт уже после всех событий завершения.
        AnalysisMonitor.Changed += OnMonitorChanged;
        AnalysisMonitor.SessionEnded += OnMonitorSessionEnded;

        Closed += (_, _) =>
        {
            _closed = true;
            _timer.Stop();
            AnalysisMonitor.Changed -= OnMonitorChanged;
            AnalysisMonitor.SessionEnded -= OnMonitorSessionEnded;
        };

        Refresh();
        _timer.Start();
    }

    private void OnMonitorChanged() => ScheduleRefresh();

    /// <summary>Конец сессии: финальное обновление ставится в очередь с низким
    /// приоритетом, чтобы отработать после ещё не выполненных обработчиков
    /// статусов (они приходят в UI-поток раньше, но стоят в очереди выше).</summary>
    private void OnMonitorSessionEnded(bool cancelled) => ScheduleRefresh();

    /// <summary>Обновление по событию, без накопления повторов: несколько
    /// событий подряд схлопываются в один пересчёт.</summary>
    private void ScheduleRefresh()
    {
        if (_closed || _refreshScheduled) return;
        _refreshScheduled = true;
        var queued = DispatcherQueue.TryEnqueue(
            Microsoft.UI.Dispatching.DispatcherQueuePriority.Low,
            () =>
            {
                _refreshScheduled = false;
                if (!_closed) Refresh();
            });
        if (!queued) _refreshScheduled = false;
    }

    /// <summary>Порядок групп строк: анализируемые сверху, затем ожидающие, завершённые в конце.</summary>
    private static int StatusRank(MonitorFileStatus s) => s switch
    {
        MonitorFileStatus.Running => 0,
        MonitorFileStatus.Pending => 1,
        _ => 2,
    };

    private void Refresh()
    {
        if (_closed) return;

        var entries = AnalysisMonitor.Snapshot();

        // Снимки живых процессов активных файлов пишет сам монитор (по PID):
        // Snapshot() отдаёт копии, мутировать их бессмысленно.
        foreach (var e in entries)
        {
            if (e.Status != MonitorFileStatus.Running || e.Pid <= 0) continue;
            try
            {
                using var p = Process.GetProcessById(e.Pid);
                AnalysisMonitor.UpdateRuntimeStats(e.Pid,
                    p.TotalProcessorTime.ToString(@"hh\:mm\:ss"),
                    $"{p.WorkingSet64 / 1024.0 / 1024.0:F1} МБ",
                    p.Threads.Count.ToString());
            }
            catch
            {
                // процесс уже завершился или недоступен - снимок обнуляем
                AnalysisMonitor.ClearRuntimeStats(e.Pid);
            }
        }
        entries = AnalysisMonitor.Snapshot(); // со свежими снимками процессов

        // Анализируемые файлы - вверху, завершённые опускаются в конец
        // (внутри групп исходный порядок очереди сохраняется).
        var ordered = entries
            .Select((e, idx) => (e, idx))
            .OrderBy(t => StatusRank(t.e.Status))
            .ThenBy(t => t.idx)
            .Select(t => t.e)
            .ToList();

        // Состав/порядок синхронизируются точечными Remove/Insert по _rowsView:
        // контейнер пересоздаётся только у затронутой строки (переустановка
        // ItemsSource на каждый переход статуса пересоздавала все контейнеры).
        SyncRows(ordered);

        // Значения (PID/CPU/память/пульс) обновляются в существующие строки.
        foreach (var e in ordered)
        {
            if (_rowsByKey.TryGetValue(e.Key, out var row))
                row.Apply(e);
        }

        RefreshThreadCards(entries);

        SummaryText.Text =
            $"Файлов: {entries.Count}" +
            $" · В ожидании: {entries.Count(x => x.Status == MonitorFileStatus.Pending)}" +
            $" · Анализируется: {entries.Count(x => x.Status == MonitorFileStatus.Running)}" +
            $" · Завершено: {entries.Count(x => x.Status == MonitorFileStatus.Done)}" +
            $" · Ошибки: {entries.Count(x => x.Status == MonitorFileStatus.Failed)}" +
            $" · Отменено: {entries.Count(x => x.Status == MonitorFileStatus.Cancelled)}";

        SessionText.Text = AnalysisMonitor.IsSessionActive
            ? "Сессия анализа выполняется"
            : "Сессия анализа завершена";
    }

    /// <summary>Синхронизация строк с записями монитора: VM создаётся один раз
    /// на файл (по ключу) и переживает пересортицы; ушедшие записи убираются;
    /// порядок применяется точечными Remove/Insert (ObservableListSync).</summary>
    private void SyncRows(IReadOnlyList<MonitorEntry> ordered)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var target = new List<TaskRowViewModel>(ordered.Count);
        foreach (var e in ordered)
        {
            seen.Add(e.Key);
            if (!_rowsByKey.TryGetValue(e.Key, out var row))
            {
                row = new TaskRowViewModel(e);
                _rowsByKey[e.Key] = row;
            }
            target.Add(row);
        }
        foreach (var key in _rowsByKey.Keys.Where(k => !seen.Contains(k)).ToList())
            _rowsByKey.Remove(key);

        ObservableListSync.Sync(_rowsView, target);
    }

    /// <summary>
    /// Карточки пула рабочих потоков: слоты нумеруются с 1 по числу выбранных
    /// потоков анализа; занятые слоты (в порядке очереди) показывают свой файл.
    /// Пересобираются только когда меняется набор занятых слотов и файлов.
    /// </summary>
    private void RefreshThreadCards(IReadOnlyList<MonitorEntry> entries)
    {
        if (entries.Count == 0)
        {
            ThreadsPanel.Visibility = Visibility.Collapsed;
            ThreadCards.ItemsSource = null;
            _lastCardsSignature = "";
            return;
        }

        ThreadsPanel.Visibility = Visibility.Visible;

        var busy = entries
            .Where(x => x.Status == MonitorFileStatus.Running)
            .ToList();

        // Карточек ровно столько, сколько выбрано потоков IDA: карточка - это
        // слот пула, а не отдельный процесс. Раньше стояло
        // Math.Max(busy.Count, MaxWorkers), и любая лишняя запись в статусе
        // «анализируется» добавляла карточку сверх выбранного числа потоков.
        var slotCount = Math.Max(1, AnalysisMonitor.MaxWorkers);
        var signature = string.Join("|", busy.Take(slotCount).Select(x => x.FileName));
        if (signature == _lastCardsSignature) return;
        _lastCardsSignature = signature;

        var cards = new List<TaskThreadCard>(slotCount);
        for (int i = 0; i < slotCount; i++)
        {
            var busyHere = i < busy.Count;
            cards.Add(new TaskThreadCard
            {
                IsBusy = busyHere,
                Title = $"Поток {i + 1}",
                FileName = busyHere ? busy[i].FileName : "Свободен",
            });
        }

        ThreadCards.ItemsSource = cards;
    }
}
