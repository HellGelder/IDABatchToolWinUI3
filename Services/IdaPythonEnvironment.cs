using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace IDABatchToolWinUI.Services;

/// <summary>Сведения об одном пакете в IDAPython: имя (pip-нотация) и версия, null = не установлен.</summary>
public sealed record IdaPackageInfo(string Name, string? Version)
{
    public bool Installed => Version != null;
}

/// <summary>Результат проверки пакетов IDAPython через idat + check_ida_packages.py.</summary>
public sealed record IdaPythonCheckResult(
    bool Ok,
    string? IdatPath,
    string? PythonPath,
    string? PythonVersion,
    string? IdaVersion,
    IReadOnlyList<IdaPackageInfo> Packages,
    string? Error)
{
    public IReadOnlyList<IdaPackageInfo> Missing =>
        Packages.Where(p => !p.Installed).ToList();

    public bool AllInstalled => Ok && Missing.Count == 0;
}

/// <summary>
/// Проверка пакетов Python, нужных ML-эвристикам Diaphora
/// (scripts/diaphora/requirements.txt), в интерпретаторе IDAPython.
/// Запускает idat.exe -A -t -S"check_ida_packages.py" (пустая база, скрипт пишет
/// результат в JSON: stdout idat при перенаправлении пуст). Установку недостающих
/// приложение не выполняет - собирает готовую команду pip (BuildInstallCommand),
/// которую пользователь запускает сам. Диалог с командой - в
/// IdaPythonEnvironmentUi (UI-слой), сервис UI не трогает.
/// </summary>
public static class IdaPythonEnvironment
{
    /// <summary>Пакеты из scripts/diaphora/requirements.txt (источник истины для теста).</summary>
    public static readonly string[] RequiredPackages =
        { "cdifflib", "scikit-learn", "joblib", "pandas", "numpy" };

    /// <summary>idat стартует не мгновенно + sklearn импортируется тяжело: даём минуту.</summary>
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(60);

    /// <summary>Путь к скрипту проверки: scripts\ рядом с exe приложения.</summary>
    public static string CheckScriptPath => Path.Combine(AppConstants.ScriptsDir, "check_ida_packages.py");

    public static Task<IdaPythonCheckResult> CheckAsync(string idatPath, CancellationToken ct = default)
        => Task.Run(() => Check(idatPath), ct);

    public static IdaPythonCheckResult Check(string idatPath)
    {
        if (!File.Exists(idatPath))
            return new IdaPythonCheckResult(false, idatPath, null, null, null,
                EmptyPackages(), "idat.exe не найден");
        if (!File.Exists(CheckScriptPath))
            return new IdaPythonCheckResult(false, idatPath, null, null, null,
                EmptyPackages(), "Скрипт проверки не найден (scripts\\check_ida_packages.py)");

        var jsonPath = Path.Combine(Path.GetTempPath(), $"idabatchtool_idaenv_{Guid.NewGuid():N}.json");
        var logPath = Path.Combine(Path.GetTempPath(), $"idabatchtool_idaenv_{Guid.NewGuid():N}.log");
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = idatPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            // -t: пустая база без входного файла (проверке базы не нужны);
            // без кавычек внутри -S - ArgumentList сам экранирует (см. DiaphoraService).
            psi.ArgumentList.Add("-A");
            psi.ArgumentList.Add("-t");
            psi.ArgumentList.Add($"-S\"{CheckScriptPath}\" out=\"{jsonPath}\"");
            psi.ArgumentList.Add($"-L{logPath}");

            using var proc = Process.Start(psi);
            if (proc == null)
                return new IdaPythonCheckResult(false, idatPath, null, null, null,
                    EmptyPackages(), "idat.exe не запустился");
            if (!proc.WaitForExit(CheckTimeout))
            {
                try { proc.Kill(entireProcessTree: true); } catch { /* уже завершён */ }
                return new IdaPythonCheckResult(false, idatPath, null, null, null,
                    EmptyPackages(), "IDA не ответила за отведённое время");
            }

            if (!File.Exists(jsonPath))
                return new IdaPythonCheckResult(false, idatPath, null, null, null,
                    EmptyPackages(), "Скрипт не записал результат (см. лог " + logPath + ")");

            return ParseResult(File.ReadAllText(jsonPath), idatPath);
        }
        catch (Exception e)
        {
            return new IdaPythonCheckResult(false, idatPath, null, null, null,
                EmptyPackages(), "Ошибка запуска IDA: " + e.Message);
        }
        finally
        {
            TryDelete(jsonPath);
            TryDelete(logPath);
        }
    }

    /// <summary>Разбор JSON, записанного check_ida_packages.py. Отдельный метод - для юнит-тестов.</summary>
    public static IdaPythonCheckResult ParseResult(string json, string? idatPath = null)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
                return Fail(idatPath, "Формат результата не распознан");
            // Скрипт при исключении пишет {"ok": false, "error": ...} без packages:
            // текст ошибки важнее сообщения о формате.
            if (!root.TryGetProperty("packages", out var packages))
                return Fail(idatPath,
                    root.TryGetProperty("error", out var err0) && err0.ValueKind == JsonValueKind.String
                        ? err0.GetString()!
                        : "Формат результата не распознан");

            var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in packages.EnumerateObject())
                dict[prop.Name] = prop.Value.ValueKind == JsonValueKind.String
                    ? prop.Value.GetString()
                    : null;

            var list = new List<IdaPackageInfo>();
            foreach (var name in RequiredPackages)
                list.Add(new IdaPackageInfo(name, dict.GetValueOrDefault(name)));

            return new IdaPythonCheckResult(
                root.TryGetProperty("ok", out var ok) && ok.ValueKind == JsonValueKind.True,
                idatPath,
                root.TryGetProperty("python", out var py) ? py.GetString() : null,
                root.TryGetProperty("python_version", out var pyv) ? pyv.GetString() : null,
                root.TryGetProperty("ida_version", out var ida) ? ida.GetString() : null,
                list,
                root.TryGetProperty("error", out var err) ? err.GetString() : null);
        }
        catch (JsonException)
        {
            return Fail(idatPath, "Результат не является корректным JSON");
        }
    }

    private static IdaPythonCheckResult Fail(string? idatPath, string error)
        => new(false, idatPath, null, null, null, EmptyPackages(), error);

    private static IReadOnlyList<IdaPackageInfo> EmptyPackages() =>
        RequiredPackages.Select(n => new IdaPackageInfo(n, null)).ToList();

    /// <summary>
    /// Готовая команда pip для ручной установки недостающих пакетов в интерпретатор
    /// IDAPython: «"C:\...\python.exe" -m pip install pkg1 pkg2 ...». Путь в кавычках
    /// (Program Files с пробелами), имена пакетов - как в requirements.txt.
    /// Установку приложение не выполняет - команду запускает пользователь.
    /// </summary>
    public static string BuildInstallCommand(IReadOnlyList<string> packages, string pythonExe)
    {
        var pkgs = string.Join(" ", packages);
        return pythonExe.Contains(' ')
            ? $"\"{pythonExe}\" -m pip install {pkgs}"
            : $"{pythonExe} -m pip install {pkgs}";
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { /* не критично */ }
    }
}
