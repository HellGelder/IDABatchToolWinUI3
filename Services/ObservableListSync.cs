using System.Collections.ObjectModel;

namespace IDABatchToolWinUI.Services;

/// <summary>
/// Синхронизация ObservableCollection с целевым составом/порядком точечными
/// Remove/Insert. Коллекция привязывается к ItemsSource один раз: WinUI
/// пересоздаёт контейнер только у затронутого элемента. Полная же пересборка
/// ItemsSource (новый список на каждое изменение статуса строки) заставляет
/// WinUI пересоздавать ВСЕ контейнеры таблицы - на сотнях строк за прогон
/// это гигабайты памяти и «Не отвечает» (DiffPage и TaskManagerWindow).
/// </summary>
public static class ObservableListSync
{
    /// <summary>Приводит <paramref name="view"/> к составу и порядку <paramref name="target"/>.
    /// Только Add/Remove - WinUI трактует Move/Replace как Reset (полная регенерация).</summary>
    public static void Sync<T>(ObservableCollection<T> view, IReadOnlyList<T> target)
    {
        // Совпадает поэлементно - выходим без единой операции и аллокации
        if (view.Count == target.Count)
        {
            var same = true;
            for (int i = 0; i < target.Count; i++)
                if (!EqualityComparer<T>.Default.Equals(view[i], target[i])) { same = false; break; }
            if (same) return;
        }

        // Ушедшие из цели - наружу (обратный проход: индексы не плывут)
        if (view.Count > 0)
        {
            var targetSet = new HashSet<T>(target);
            for (int i = view.Count - 1; i >= 0; i--)
                if (!targetSet.Contains(view[i]))
                    view.RemoveAt(i);
        }

        // Перенос к целевым позициям: после шага i первые i+1 элементы совпадают
        // с target[0..i]. Хотимый элемент стоит либо на i, либо позже - раньше
        // стоять не может, там уже выставлены правильные.
        for (int i = 0; i < target.Count; i++)
        {
            var cur = view.IndexOf(target[i]);
            if (cur == i) continue;
            if (cur >= 0) view.RemoveAt(cur);
            view.Insert(i, target[i]);
        }
    }
}
