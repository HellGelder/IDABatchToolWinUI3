namespace IDABatchToolWinUI.Services;

/// <summary>
/// Состояние проверки пакетов IDAPython (Diaphora) на всё приложение: один запуск
/// idat со скриптом проверки (до минуты) при первом открытии вкладки «Конфигурация»,
/// общий результат для инфобара. Повторные открытия вкладки ничего не запускают.
/// </summary>
public static class IdaPackagesCheckState
{
    private static readonly object Gate = new();
    private static IdaPythonCheckResult? _result;
    private static bool _started;

    /// <summary>Проверка завершилась - подписчики обновляют UI.</summary>
    public static event Action? Changed;

    public static IdaPythonCheckResult? Result
    {
        get { lock (Gate) return _result; }
    }

    /// <summary>Запустить фоновую проверку один раз (повторные вызовы игнорируются).
    /// true = проверка уже была запущена ранее, запускать не нужно.</summary>
    public static bool Start()
    {
        lock (Gate)
        {
            if (_started) return true;
            _started = true;
        }

        // idat ищем на момент проверки (пользователь мог указать путь до этого).
        var idatPath = ToolLocator.GetIdaExecutable(App.ConfigStore.Current);
        AppLog.Info("Проверка пакетов IDAPython: старт");
        _ = Task.Run(() =>
        {
            var result = IdaPythonEnvironment.Check(idatPath);
            lock (Gate) _result = result;
            if (result.AllInstalled)
                AppLog.Info("Проверка пакетов IDAPython: все на месте");
            else if (result.Error != null)
                AppLog.Info($"Проверка пакетов IDAPython не удалась: {result.Error}");
            else
                AppLog.Info("Проверка пакетов IDAPython: нет " +
                            string.Join(", ", result.Missing.Select(p => p.Name)));
            RaiseChanged();
        });
        return false;
    }

    /// <summary>Только для тестов: сбросить состояние.</summary>
    internal static void ResetForTests()
    {
        lock (Gate)
        {
            _result = null;
            _started = false;
        }
    }

    private static void RaiseChanged()
    {
        try { Changed?.Invoke(); }
        catch (Exception ex) { AppLog.Error("Обработчик состояния пакетов IDAPython", ex); }
    }
}
