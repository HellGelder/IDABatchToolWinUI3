using System.Text.Json;
using IDABatchToolWinUI.Services;
using Xunit;

namespace IDABatchToolWinUI.Tests;

/// <summary>Парсер результата check_ida_packages.py + сверка списка пакетов
/// с scripts/diaphora/requirements.txt (источник истины).</summary>
public class IdaPythonEnvironmentTests
{
    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, "IDABatchToolWinUI.csproj")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Корень репо не найден");
    }

    [Fact]
    public void Parse_AllPackagesPresent_ReturnsVersionsAndOk()
    {
        const string json = """
            {"ok": true,
             "python": "C:\\ida\\python.exe", "python_version": "3.11.5", "ida_version": "9.3",
             "packages": {"cdifflib": "1.0.6", "scikit-learn": "1.4.0", "joblib": "1.3.2",
                          "pandas": "2.2.0", "numpy": "1.26.4"}}
            """;

        var result = IdaPythonEnvironment.ParseResult(json, "idat.exe");

        Assert.True(result.Ok);
        Assert.True(result.AllInstalled);
        Assert.Equal(5, result.Packages.Count);
        Assert.Equal("1.0.6", result.Packages.Single(p => p.Name == "cdifflib").Version);
        Assert.Equal("1.4.0", result.Packages.Single(p => p.Name == "scikit-learn").Version);
        Assert.Equal("C:\\ida\\python.exe", result.PythonPath);
        Assert.Equal("3.11.5", result.PythonVersion);
        Assert.Equal("9.3", result.IdaVersion);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Parse_MissingPackages_ListedInMissing()
    {
        const string json = """
            {"ok": false, "python": "p.exe", "python_version": "3.11.5", "ida_version": null,
             "packages": {"cdifflib": null, "scikit-learn": "1.4.0", "joblib": null,
                          "pandas": "2.2.0", "numpy": "1.26.4"}}
            """;

        var result = IdaPythonEnvironment.ParseResult(json);

        Assert.False(result.AllInstalled);
        var missing = result.Missing.Select(p => p.Name).ToList();
        Assert.Equal(new[] { "cdifflib", "joblib" }, missing);
        Assert.True(result.Packages.Single(p => p.Name == "scikit-learn").Installed);
    }

    [Fact]
    public void Parse_ErrorResult_PropagatesError()
    {
        const string json = """{"ok": false, "error": "boom"}""";

        var result = IdaPythonEnvironment.ParseResult(json);

        Assert.False(result.Ok);
        Assert.False(result.AllInstalled);
        Assert.Equal("boom", result.Error);
        // Пакеты без данных - все не установлены, но без падения.
        Assert.Equal(5, result.Packages.Count);
        Assert.All(result.Packages, p => Assert.False(p.Installed));
    }

    [Fact]
    public void Parse_BrokenJson_ReturnsFailResult()
    {
        var result = IdaPythonEnvironment.ParseResult("{not json");

        Assert.False(result.Ok);
        Assert.False(result.AllInstalled);
        Assert.NotNull(result.Error);
        Assert.Equal(5, result.Packages.Count);
    }

    [Fact]
    public void Parse_MissingPackagesKey_ReturnsFailResult()
    {
        var result = IdaPythonEnvironment.ParseResult("""{"ok": true}""");

        Assert.False(result.Ok);
        Assert.NotNull(result.Error);
    }

    [Fact]
    public void Parse_PythonHomeField_ParsedAsPythonPath()
    {
        // Скрипт пишет "python" = полный путь к python.exe интерпретатора
        // IDAPython (exec_prefix, а не sys.executable - тот указывает на idat.exe).
        const string json = """
            {"ok": true, "python": "C:\\Python314\\python.exe",
             "python_home": "C:\\Python314", "python_version": "3.14.4",
             "packages": {"cdifflib": "1.0", "scikit-learn": "1.4", "joblib": "1.3",
                          "pandas": "2.2", "numpy": "1.26"}}
            """;

        var result = IdaPythonEnvironment.ParseResult(json);

        Assert.Equal("C:\\Python314\\python.exe", result.PythonPath);
        Assert.Equal("3.14.4", result.PythonVersion);
        Assert.True(result.AllInstalled);
    }

    [Fact]
    public void RequiredPackages_MatchDiaphoraRequirements()
    {
        var reqPath = Path.Combine(RepoRoot(), "scripts", "diaphora", "requirements.txt");
        var expected = File.ReadAllLines(reqPath)
            .Select(l => l.Trim())
            .Where(l => l.Length > 0 && !l.StartsWith('#'))
            .ToList();

        Assert.Equal(expected, IdaPythonEnvironment.RequiredPackages.ToList());
    }

    [Fact]
    public void Missing_AfterJsonRoundtrip_KeepsPipNames()
    {
        // Реальная схема скрипта: ключи - pip-имена, значение null у отсутствующих.
        var payload = JsonSerializer.Serialize(new
        {
            ok = false,
            packages = IdaPythonEnvironment.RequiredPackages.ToDictionary(
                n => n, _ => (string?)"1.2.3"),
        });
        payload = payload.Replace("\"joblib\":\"1.2.3\"", "\"joblib\":null");

        var result = IdaPythonEnvironment.ParseResult(payload);

        Assert.Equal(new[] { "joblib" }, result.Missing.Select(p => p.Name).ToList());
    }

    [Fact]
    public void BuildInstallCommand_QuotesPathWithSpaces_ListsPackages()
    {
        var cmd = IdaPythonEnvironment.BuildInstallCommand(
            new[] { "cdifflib", "joblib" }, @"C:\Program Files\Python314\python.exe");

        Assert.Equal(
            "\"C:\\Program Files\\Python314\\python.exe\" -m pip install cdifflib joblib",
            cmd);
    }

    [Fact]
    public void BuildInstallCommand_PathWithoutSpaces_Unquoted()
    {
        var cmd = IdaPythonEnvironment.BuildInstallCommand(
            new[] { "numpy" }, @"C:\Python314\python.exe");

        Assert.Equal(@"C:\Python314\python.exe -m pip install numpy", cmd);
    }

    [Fact]
    public void BuildInstallCommand_FromCheckResult_UsesAllMissing()
    {
        const string json = """
            {"ok": false, "python": "C:\\Program Files\\Python314\\python.exe",
             "packages": {"cdifflib": null, "scikit-learn": null, "joblib": null,
                          "pandas": null, "numpy": null}}
            """;

        var result = IdaPythonEnvironment.ParseResult(json);
        var cmd = IdaPythonEnvironment.BuildInstallCommand(
            result.Missing.Select(p => p.Name).ToList(), result.PythonPath!);

        Assert.Equal(
            "\"C:\\Program Files\\Python314\\python.exe\" -m pip install "
            + string.Join(" ", IdaPythonEnvironment.RequiredPackages),
            cmd);
    }
}
