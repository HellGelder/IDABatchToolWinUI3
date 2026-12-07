using System.Collections.ObjectModel;
using IDABatchToolWinUI.Services;
using Xunit;

namespace IDABatchToolWinUI.Tests;

/// <summary>
/// Тесты ObservableListSync: приведение ObservableCollection к целевому
/// составу/порядку точечными Remove/Insert. Гонки DiffPage/TaskManagerWindow:
/// переустановка ItemsSource пересоздаёт все контейнеры WinUI - порядок
/// теперь применяется по постоянной коллекции (регрессия 2026-12-07).
/// </summary>
public sealed class ObservableListSyncTests
{
    private static ObservableCollection<string> View(params string[] items) => new(items);

    [Fact]
    public void Sync_IdenticalList_NoOp()
    {
        var view = View("a", "b", "c");
        ObservableListSync.Sync(view, new[] { "a", "b", "c" });
        Assert.Equal(new[] { "a", "b", "c" }, view);
        // CollectionChanged не поднимался: без операций нет и перерисовок.
        Assert.Equal(0, CountChanges(view, () =>
            ObservableListSync.Sync(view, new[] { "a", "b", "c" })));
    }

    [Fact]
    public void Sync_Reorder_MovesOnlyMisplaced()
    {
        // «Активные наверх»: b поднялась, a опустилась - порядок остальных не тронут
        var view = View("a", "b", "c", "d");
        ObservableListSync.Sync(view, new[] { "b", "a", "c", "d" });
        Assert.Equal(new[] { "b", "a", "c", "d" }, view);
        // Только у перемещённых строк пересоздаются контейнеры: remove+insert
        Assert.Equal(4, CountChanges(view, () =>
            ObservableListSync.Sync(view, new[] { "c", "b", "d", "a" })));
    }

    [Fact]
    public void Sync_AddsNew_InTargetPosition()
    {
        var view = View("a", "c");
        ObservableListSync.Sync(view, new[] { "a", "b", "c" });
        Assert.Equal(new[] { "a", "b", "c" }, view);
    }

    [Fact]
    public void Sync_RemovesGone()
    {
        var view = View("a", "b", "c");
        ObservableListSync.Sync(view, new[] { "b" });
        Assert.Equal(new[] { "b" }, view);
    }

    [Fact]
    public void Sync_EmptyView_FillsInTargetOrder()
    {
        var view = new ObservableCollection<string>();
        ObservableListSync.Sync(view, new[] { "x", "y", "z" });
        Assert.Equal(new[] { "x", "y", "z" }, view);
    }

    [Fact]
    public void Sync_EmptyTarget_Clears()
    {
        var view = View("a", "b");
        ObservableListSync.Sync(view, Array.Empty<string>());
        Assert.Empty(view);
    }

    [Fact]
    public void Sync_LargeShuffle_MatchesTarget()
    {
        var source = Enumerable.Range(0, 270).Select(i => $"row{i}").ToList();
        var view = new ObservableCollection<string>(source);
        // «Активные наверх»: несколько строк подняты в начало, прочие по порядку
        var moved = new[] { "row200", "row120", "row55" };
        var target = moved.Concat(source.Except(moved)).ToList();

        ObservableListSync.Sync(view, target);

        Assert.Equal(target, view);
    }

    /// <summary>Число событий CollectionChanged за действие.</summary>
    private static int CountChanges(ObservableCollection<string> view, Action action)
    {
        int count = 0;
        void Handler(object? s, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) => count++;
        view.CollectionChanged += Handler;
        try { action(); } finally { view.CollectionChanged -= Handler; }
        return count;
    }
}
