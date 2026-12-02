using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IDABatchToolWinUI.Models;

/// <summary>
/// Карточка ядра модульного Git-сравнения (по образцу карточек мини-диспетчера
/// анализа): номер ядра, текущий модуль, прогресс по файлам, состояние и две
/// подкарточки сторон хеширования - «Поток 1 (OLD)» / «Поток 2 (NEW)».
/// Обновляется только с UI-потока (колбэки сервиса пробрасываются через
/// батч-таймер FlushGitUiUpdates, значения под замком копируются до применения).
/// </summary>
public sealed class ThreadCardViewModel : INotifyPropertyChanged
{
    public ThreadCardViewModel(int index) => Title = $"Ядро {index}";

    public string Title { get; }

    private string _module = "-";
    public string ModuleText { get => _module; private set { _module = value; Raise(); } }

    private string _state = "ожидание";
    public string StateText { get => _state; private set { _state = value; Raise(); } }

    private string _progress = "";
    public string ProgressText { get => _progress; private set { _progress = value; Raise(); } }

    private string _side1 = "";
    public string Side1Text { get => _side1; private set { _side1 = value; Raise(); } }

    private string _side2 = "";
    public string Side2Text { get => _side2; private set { _side2 = value; Raise(); } }

    /// <summary>Ядро взяло модуль.</summary>
    public void SetModule(string module)
    {
        ModuleText = module;
        StateText = "работает";
        ProgressText = "";
        Side1Text = "Поток 1 (OLD): ожидание";
        Side2Text = "Поток 2 (NEW): ожидание";
    }

    /// <summary>Прогресс по файлам внутри модуля (фаза диффа).</summary>
    public void SetProgress(int current, int total) => ProgressText = $"файл {current}/{total}";

    /// <summary>Прогресс стороны хеширования. side: 0 = OLD (поток 1), 1 = NEW (поток 2).
    /// total == 0 - сторона не содержит хешируемых файлов (модуль новый/удалён целиком).
    /// Повтор той же строки не поднимает PropertyChanged (тики приходят чаще, чем меняются счётчики).</summary>
    public void SetSideProgress(int side, int current, int total)
    {
        var text = total == 0 ? "—" : $"файл {current}/{total}";
        text = side == 0 ? $"Поток 1 (OLD): {text}" : $"Поток 2 (NEW): {text}";
        if (side == 0) { if (Side1Text != text) Side1Text = text; }
        else { if (Side2Text != text) Side2Text = text; }
    }

    /// <summary>Пул ядра опустел - ядро добирает чужие модули или закончило работу.</summary>
    public void SetIdle()
    {
        ModuleText = "-";
        StateText = "свободен";
        ProgressText = "";
        Side1Text = "";
        Side2Text = "";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Raise([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
