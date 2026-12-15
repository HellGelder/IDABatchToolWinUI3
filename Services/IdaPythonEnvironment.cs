using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace IDABatchToolWinUI.Services;

/// <summary>Сведения об одном пакете в IDAPython: имя (pip-нотация) и версия, null = не установлен.</summary>
public sealed record IdaPackageInfo(string Name, string? Version)
{
    public bool Installed => Version != null;
}

/// <summary>Результат проверки пакетов Python (дифф-фазы Diaphora / IDAPython).</summary>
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
/// (scripts/diaphora/requirements.txt), в интерпретаторе, которым реально
/// выполняется дифф-фаза (AppConstants.PythonwPath - pythonw/python.exe).
/// Дополнительно умеет проверять IDAPython (idat.exe -A -t -S...), если передан
/// idat. Установку недостающих приложение не выполняет - собирает готовую
/// команду pip (BuildInstallCommand), которую пользователь запускает сам.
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

    public static Task<IdaPythonCheckResult> CheckAsync(string interpreterPath, CancellationToken ct = default)
        => Task.Run(() => Check(interpreterPath), ct);

    /// <summary>
    /// Проверить пакеты в интерпретаторе. Если это idat.exe - запуск через
    /// IDAPython (idat -A -t -S скрипт), иначе (pythonw/python.exe) - обычный
    /// запуск скрипта этим интерпретатором (именно так работает дифф Diaphora).
    /// </summary>
    public static IdaPythonCheckResult Check(string interpreterPath)
    {
        interpreterPath = ResolveInterpreter(interpreterPath);
        var isIdat = Path.GetFileName(interpreterPath)
            .StartsWith("idat", StringComparison.OrdinalIgnoreCase);

        if (!File.Exists(interpreterPath))
            return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                EmptyPackages(), "Интерпретатор не найден: " + interpreterPath);
        if (!File.Exists(CheckScriptPath))
            return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                EmptyPackages(), "Скрипт проверки не найден (scripts\\check_ida_packages.py)");

        var jsonPath = Path.Combine(Path.GetTempPath(), $"idabatchtool_pyenv_{Guid.NewGuid():N}.json");
        var logPath = Path.Combine(Path.GetTempPath(), $"idabatchtool_pyenv_{Guid.NewGuid():N}.log");
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = interpreterPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };
            if (isIdat)
            {
                // -t: пустая база без входного файла (проверке базы не нужны);
                // без кавычек внутри -S - ArgumentList сам экранирует (см. DiaphoraService).
                psi.ArgumentList.Add("-A");
                psi.ArgumentList.Add("-t");
                psi.ArgumentList.Add($"-S\"{CheckScriptPath}\" out=\"{jsonPath}\"");
                psi.ArgumentList.Add($"-L{logPath}");
            }
            else
            {
                psi.ArgumentList.Add(CheckScriptPath);
                psi.ArgumentList.Add($"out={jsonPath}");
            }

            using var proc = Process.Start(psi);
            if (proc == null)
                return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                    EmptyPackages(), "Не удалось запустить интерпретатор");
            if (!proc.WaitForExit(CheckTimeout))
            {
                try { proc.Kill(entireProcessTree: true); } catch { /* уже завершён */ }
                return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                    EmptyPackages(), "Проверка не ответила за отведённое время");
            }

            if (!File.Exists(jsonPath))
                return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                    EmptyPackages(), "Скрипт не записал результат (см. лог " + logPath + ")");

            return ParseResult(File.ReadAllText(jsonPath), interpreterPath);
        }
        catch (Exception e)
        {
            return new IdaPythonCheckResult(false, interpreterPath, null, null, null,
                EmptyPackages(), "Ошибка запуска интерпретатора: " + e.Message);
        }
        finally
        {
            TryDelete(jsonPath);
            TryDelete(logPath);
        }
    }

    /// <summary>Абсолютный путь: «pythonw.exe» из PATH раскрывается через PATH.</summary>
    private static string ResolveInterpreter(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        if (Path.IsPathFullyQualified(path)) return path;
        var found = PythonHelper.FindOnPath(path);
        return found ?? path;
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

    /// <summary>Результат «проверка не выполнена» (для внешних обработчиков ошибок запуска).</summary>
    public static IdaPythonCheckResult FailResult(string? idatPath, string error)
        => Fail(idatPath, error);

    private static IdaPythonCheckResult Fail(string? idatPath, string error)
        => new(false, idatPath, null, null, null, EmptyPackages(), error);

    private static IReadOnlyList<IdaPackageInfo> EmptyPackages() =>
        RequiredPackages.Select(n => new IdaPackageInfo(n, null)).ToList();

    /// <summary>
    /// Готовая команда pip для ручной установки недостающих пакетов в интерпретатор
    /// Python (дифф-фазы Diaphora): «"C:\...\python.exe" -m pip install pkg1 pkg2 ...».
    /// Путь в кавычках (Program Files с пробелами), имена пакетов - как в
    /// requirements.txt. Установку приложение не выполняет - команду запускает пользователь.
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
