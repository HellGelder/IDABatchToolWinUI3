namespace IDABatchToolWinUI.Services;

/// <summary>
/// Состояние проверки пакетов Python для ML-эвристик Diaphora на всё приложение:
/// один запуск проверки при первом открытии вкладки «Конфигурация», общий
/// результат для блока «Пакеты Python для Diaphora». Проверяется тот же
/// интерпретатор, которым выполняется дифф-фаза Diaphora (AppConstants.PythonwPath):
/// именно ему нужны scikit-learn/joblib/pandas/cdifflib/numpy. Повторные открытия
/// вкладки результат переиспользуют, кнопка «Проверить снова» запускает заново.
/// </summary>
public static class IdaPackagesCheckState
{
    private static readonly object Gate = new();
    private static IdaPythonCheckResult? _result;
    private static bool _running;

    /// <summary>Проверка завершилась - подписчики обновляют UI.</summary>
    public static event Action? Changed;

    public static IdaPythonCheckResult? Result
    {
        get { lock (Gate) return _result; }
    }

    /// <summary>Проверка выполняется прямо сейчас.</summary>
    public static bool IsRunning
    {
        get { lock (Gate) return _running; }
    }

    /// <summary>
    /// Запустить фоновую проверку. force = false: только если её ещё не запускали
    /// (повторные открытия вкладки переиспользуют результат); force = true:
    /// перепроверить заново (например, после установки пакетов).
    /// </summary>
    public static void Start(bool force = false)
    {
        lock (Gate)
        {
            if (_running) return;
            if (_result != null && !force) return;
            _running = true;
            if (force) _result = null;
        }

        AppLog.Info(force
            ? "Проверка пакетов Python для Diaphora: повторный запуск"
            : "Проверка пакетов Python для Diaphora: старт");
        _ = Task.Run(() =>
        {
            IdaPythonCheckResult result;
            try
            {
                result = IdaPythonEnvironment.Check(AppConstants.PythonwPath);
            }
            catch (Exception ex)
            {
                result = IdaPythonEnvironment.FailResult(null, "Ошибка проверки: " + ex.Message);
            }

            lock (Gate)
            {
                _result = result;
                _running = false;
            }

            if (result.AllInstalled)
                AppLog.Info("Проверка пакетов Python для Diaphora: все на месте");
            else if (result.Error != null)
                AppLog.Info($"Проверка пакетов Python для Diaphora не удалась: {result.Error}");
            else
                AppLog.Info("Проверка пакетов Python для Diaphora: нет " +
                            string.Join(", ", result.Missing.Select(p => p.Name)));
            RaiseChanged();
        });
    }

    /// <summary>Только для тестов: сбросить состояние.</summary>
    internal static void ResetForTests()
    {
        lock (Gate)
        {
            _result = null;
            _running = false;
        }
    }

    private static void RaiseChanged()
    {
        try { Changed?.Invoke(); }
        catch (Exception ex) { AppLog.Error("Обработчик состояния пакетов Python для Diaphora", ex); }
    }
}
