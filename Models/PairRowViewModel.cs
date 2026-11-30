using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace IDABatchToolWinUI.Models;

/// <summary>
/// Модель пары в дереве сопоставленных пар (вкладка «Бинарное сравнение»).
/// Дерево отвечает только за выбор: галка, имя, размер. Живая информация
/// по парам (этап, PID, CPU, статусы движков) живёт в мини-диспетчере
/// (DiffTaskRowViewModel), связанном с этой моделью через Src.
/// </summary>
public sealed class PairRowViewModel : INotifyPropertyChanged
{
    private bool _isSelected = true;

    public required DiffPair Pair { get; init; }
    public string RelKey => Pair.RelKey;
    public string ToolTip => $"{Pair.Primary}\n{Pair.Secondary}";
    public string SizeText { get; init; } = "";

    public bool IsSelected
    {
        get => _isSelected;
        set { if (_isSelected != value) { _isSelected = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
