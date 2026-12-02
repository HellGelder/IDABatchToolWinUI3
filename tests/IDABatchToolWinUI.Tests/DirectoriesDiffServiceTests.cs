using IDABatchToolWinUI.Services;
using Xunit;

namespace IDABatchToolWinUI.Tests;

/// <summary>
/// Тесты DirectoriesDiffService: предварительная классификация по SHA-256
/// (отсев неизменённых файлов одним проходом), содержимое unified-диффа,
/// обработка бинарных файлов, регистронезависимость путей и модульный
/// прогон. Каталоги создаются под bin тестов - %TEMP% в среде агента может
/// быть заблокирован.
/// </summary>
public sealed class DirectoriesDiffServiceTests : IDisposable
{
    private readonly string _dir =
        Path.Combine(AppContext.BaseDirectory, "test-tmp", Guid.NewGuid().ToString("N"));

    private static readonly IReadOnlyList<string> Patterns =
        DirectoriesDiffService.ParsePatterns(DirectoriesDiffService.DefaultExcludes);

    public DirectoriesDiffServiceTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); } catch { }
    }

    private void Write(string rel, string content)
    {
        var path = Path.Combine(_dir, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private void WriteBytes(string rel, byte[] bytes)
    {
        var path = Path.Combine(_dir, rel);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, bytes);
    }

    /// <summary>Прогон Run над парой деревьев old/ и new/; возвращает статистику,
    /// текст диффа и строки журнала.</summary>
    private (DirsDiffStats Stats, string Diff, List<string> Log) RunPair(bool skipBinary = false)
    {
        var outPath = Path.Combine(_dir, $"out-{Guid.NewGuid():N}.diff");
        var log = new List<string>();
        var stats = DirectoriesDiffService.Run(
            Path.Combine(_dir, "old"), Path.Combine(_dir, "new"), outPath,
            DirectoriesDiffService.DefaultContext, Patterns,
            line => log.Add(line), null, CancellationToken.None, skipBinary);
        return (stats, File.ReadAllText(outPath), log);
    }

    [Fact]
    public void IdenticalTrees_SkipsFileComparison()
    {
        Write(Path.Combine("old", "a.txt"), "1\n");
        Write(Path.Combine("old", "sub", "b.txt"), "2\n");
        Write(Path.Combine("new", "a.txt"), "1\n");
        Write(Path.Combine("new", "sub", "b.txt"), "2\n");

        var (stats, diff, log) = RunPair();

        Assert.Equal(0, stats.Modified);
        Assert.Equal(0, stats.Added);
        Assert.Equal(0, stats.Deleted);
        Assert.Equal(0, stats.Binary);
        Assert.Equal(2, stats.Unchanged);
        Assert.Equal("", diff);
        Assert.Contains(log, l => l.Contains("Контрольные суммы совпали"));
        Assert.Contains(log, l => l.Contains("пофайловое сравнение пропущено"));
    }

    [Fact]
    public void ModifiedFile_WritesUnifiedDiff()
    {
        Write(Path.Combine("old", "a.txt"), "a\nb\nc\n");
        Write(Path.Combine("new", "a.txt"), "a\nX\nc\n");

        var (stats, diff, _) = RunPair();

        Assert.Equal(1, stats.Modified);
        Assert.Equal(1, stats.TotalFiles);
        Assert.Contains("diff --git old/a.txt new/a.txt", diff);
        Assert.Contains("--- old/a.txt", diff);
        Assert.Contains("+++ new/a.txt", diff);
        Assert.Contains("@@ -1,3 +1,3 @@", diff);
        Assert.Contains("\n-b\n", diff);
        Assert.Contains("\n+X\n", diff);
        Assert.Contains("\n c\n", diff);
    }

    [Fact]
    public void AddedAndDeleted_FilesDetected()
    {
        Write(Path.Combine("old", "keep.txt"), "k\n");
        Write(Path.Combine("old", "del.txt"), "d\n");
        Write(Path.Combine("new", "keep.txt"), "k\n");
        Write(Path.Combine("new", "add.txt"), "a\n");

        var (stats, diff, _) = RunPair();

        Assert.Equal(1, stats.Added);
        Assert.Equal(1, stats.Deleted);
        Assert.Equal(0, stats.Modified);
        Assert.Contains("deleted file mode 100644", diff);
        Assert.Contains("--- old/del.txt", diff);
        Assert.Contains("+++ /dev/null", diff);
        Assert.Contains("new file mode 100644", diff);
        Assert.Contains("--- /dev/null", diff);
        Assert.Contains("+++ new/add.txt", diff);
    }

    [Fact]
    public void EolOnlyDifference_ClassifiedUnchanged()
    {
        // Различие только в EOL: хеши разные, но текст после нормализации
        // одинаковый - сравнение отдаёт «same» без блока в диффе
        Write(Path.Combine("old", "a.txt"), "a\r\nb\r\n");
        Write(Path.Combine("new", "a.txt"), "a\nb\n");

        var (stats, diff, _) = RunPair();

        Assert.Equal(0, stats.Modified);
        Assert.Equal(1, stats.Unchanged);
        Assert.Equal("", diff);
    }

    [Fact]
    public void IdenticalBinaryPair_ClassifiedUnchanged()
    {
        // Равные бинарники - не изменение (раньше помечались «Binary files differ»)
        WriteBytes(Path.Combine("old", "b.bin"), [0x01, 0x00, 0x02, 0x03]);
        WriteBytes(Path.Combine("new", "b.bin"), [0x01, 0x00, 0x02, 0x03]);

        var (stats, diff, _) = RunPair();

        Assert.Equal(0, stats.Binary);
        Assert.Equal(1, stats.Unchanged);
        Assert.Equal("", diff);
    }

    [Fact]
    public void DifferingBinaryPair_CountedAndOmittedWithSkipBinary()
    {
        WriteBytes(Path.Combine("old", "b.bin"), [0x01, 0x00, 0x02]);
        WriteBytes(Path.Combine("new", "b.bin"), [0x01, 0x00, 0x03]);

        var (withBin, diffWithBin, _) = RunPair(skipBinary: false);
        Assert.Equal(1, withBin.Binary);
        Assert.Contains("Binary files old/b.bin and new/b.bin differ", diffWithBin);

        var (skipBin, diffSkipBin, _) = RunPair(skipBinary: true);
        Assert.Equal(1, skipBin.Binary);
        Assert.DoesNotContain("Binary files", diffSkipBin);
    }

    [Fact]
    public void DeletedBinary_ClassifiedBinaryNotText()
    {
        // Удалённый бинарник: помечается «binary», а не диффуется как текст
        WriteBytes(Path.Combine("old", "b.bin"), [0x01, 0x00, 0x02]);
        Directory.CreateDirectory(Path.Combine(_dir, "new"));

        var (stats, diff, _) = RunPair();

        Assert.Equal(1, stats.Binary);
        Assert.Equal(0, stats.Deleted);
        Assert.Equal(0, stats.Modified);
        Assert.Contains("Binary files old/b.bin and new/b.bin differ", diff);
        Assert.DoesNotContain("deleted file mode", diff);
    }

    [Fact]
    public void CaseInsensitiveFileNames_PairedAsModified()
    {
        // Различие пути только регистром: пара «изменён», а не «удалён + новый»;
        // метки диффа - в нижнем регистре
        Write(Path.Combine("old", "ModA", "src", "Foo.c"), "int a;\n");
        Write(Path.Combine("new", "moda", "src", "foo.c"), "int b;\n");

        var (stats, diff, _) = RunPair();

        Assert.Equal(1, stats.Modified);
        Assert.Equal(0, stats.Added);
        Assert.Equal(0, stats.Deleted);
        Assert.Contains("diff --git old/moda/src/foo.c new/moda/src/foo.c", diff);
    }

    [Fact]
    public void ExcludedDirs_StillApplied()
    {
        Write(Path.Combine("old", "keep.txt"), "1\n");
        Write(Path.Combine("old", ".git", "config"), "x\n");
        Write(Path.Combine("new", "keep.txt"), "1\n");
        Write(Path.Combine("new", ".git", "config"), "x\n");

        var (stats, _, _) = RunPair();

        Assert.Equal(1, stats.TotalFiles);
        Assert.Equal(1, stats.Unchanged);
    }

    [Fact]
    public void DiscoverModules_MatchesNamesCaseInsensitive()
    {
        Write(Path.Combine("dold", "Rev1", "x.txt"), "1\n");
        Write(Path.Combine("dnew", "rev1", "x.txt"), "2\n");
        Write(Path.Combine("dold", "Solo", "s.txt"), "1\n");

        var modules = DirectoriesDiffService.DiscoverModules(
            Path.Combine(_dir, "dold"), Path.Combine(_dir, "dnew"));

        Assert.Equal(2, modules.Count);
        // Пара Rev1/rev1 - один модуль с каноническим именем в нижнем регистре
        var rev = modules.Single(m => m.Name == "rev1");
        Assert.NotNull(rev.OldPath);
        Assert.NotNull(rev.NewPath);
        Assert.EndsWith("Rev1", rev.OldPath, StringComparison.Ordinal);
        Assert.EndsWith("rev1", rev.NewPath, StringComparison.Ordinal);
        // Модуль только с одной стороны - полноценный участник
        var solo = modules.Single(m => m.Name == "solo");
        Assert.NotNull(solo.OldPath);
        Assert.Null(solo.NewPath);
    }

    [Fact]
    public async Task RunModulesAsync_ClassifiesKindsAndLowercaseFolders()
    {
        Write(Path.Combine("mold", "alpha", "a.txt"), "1\n");
        Write(Path.Combine("mnew", "alpha", "a.txt"), "2\n");
        Write(Path.Combine("mold", "Beta", "b.txt"), "1\n");
        Write(Path.Combine("mnew", "beta", "b.txt"), "2\n");
        Write(Path.Combine("mold", "delta", "d.txt"), "1\n");
        Write(Path.Combine("mnew", "delta", "d.txt"), "1\n");
        Write(Path.Combine("mnew", "gamma", "g.txt"), "1\n");
        Write(Path.Combine("mold", "Solo", "s.txt"), "1\n");
        var outDir = Path.Combine(_dir, "mout");

        var modules = DirectoriesDiffService.DiscoverModules(
            Path.Combine(_dir, "mold"), Path.Combine(_dir, "mnew"));
        Assert.Equal(5, modules.Count);

        var result = await DirectoriesDiffService.RunModulesAsync(
            modules,
            Path.Combine(_dir, "mold"), Path.Combine(_dir, "mnew"), outDir,
            DirectoriesDiffService.DefaultContext, Patterns, false,
            _ => { }, (_, _, _, _) => { }, (_, _, _, _, _) => { }, (_, _) => { }, (_, _) => { },
            CancellationToken.None);

        var byName = result.Outcomes.ToDictionary(o => o.Module);
        Assert.Equal(5, result.TotalModules);
        Assert.Equal("modified", byName["alpha"].Kind);
        Assert.Equal("modified", byName["beta"].Kind);
        Assert.Equal("added", byName["gamma"].Kind);
        Assert.Equal("deleted", byName["solo"].Kind);
        Assert.Equal("unchanged", byName["delta"].Kind);

        // Имена папок результата - в нижнем регистре (на Windows FS Directory.Exists
        // регистронезависим, поэтому сравниваются фактические имена каталогов);
        // unchanged-модуль папки не оставляет
        Assert.All(Directory.GetDirectories(outDir),
            d => Assert.Equal(Path.GetFileName(d).ToLowerInvariant(), Path.GetFileName(d)));
        Assert.Equal(new[] { "alpha", "beta", "gamma", "solo" },
            Directory.GetDirectories(outDir).Select(Path.GetFileName).Order().ToArray());
        Assert.False(Directory.Exists(Path.Combine(outDir, "delta")));
    }

    [Theory]
    [InlineData(8, 4, 2)]   // 4 воркера на 8-поточной машине - 2 потока на модуль
    [InlineData(8, 2, 4)]
    [InlineData(8, 1, 8)]   // один воркер забирает все ядра
    [InlineData(16, 4, 4)]
    [InlineData(4, 4, 1)]   // ядер меньше, чем потоков на модуль, - минимум 1
    [InlineData(3, 2, 1)]   // деление с остатком - вниз, не вверх
    public void ModuleHashWorkers_DividesCoresBetweenModuleWorkers(
        int cores, int moduleWorkers, int expected) =>
        Assert.Equal(expected, DirectoriesDiffService.ModuleHashWorkers(cores, moduleWorkers));

    [Fact]
    public async Task RunModulesAsync_ReportsSideProgressPerModule()
    {
        // alpha: a.txt меняется при равном размере (хешируется с обеих сторон),
        // c.txt идентичен (тоже хешируется, но Same); beta: только в NEW - чтения нет
        Write(Path.Combine("mold", "alpha", "a.txt"), "1\n");
        Write(Path.Combine("mnew", "alpha", "a.txt"), "2\n");
        Write(Path.Combine("mold", "alpha", "c.txt"), "same\n");
        Write(Path.Combine("mnew", "alpha", "c.txt"), "same\n");
        Write(Path.Combine("mnew", "beta", "b.txt"), "1\n");
        var outDir = Path.Combine(_dir, "mout");

        // Колбэки сторон приходят из параллельных потоков сервиса: только
        // потокобезопасная коллекция (List.Add под гонкой теряет элементы)
        var events = new System.Collections.Concurrent.ConcurrentQueue<
            (string Mod, bool IsOld, int Cur, int Total)>();
        var modules = DirectoriesDiffService.DiscoverModules(
            Path.Combine(_dir, "mold"), Path.Combine(_dir, "mnew"));

        await DirectoriesDiffService.RunModulesAsync(
            modules,
            Path.Combine(_dir, "mold"), Path.Combine(_dir, "mnew"), outDir,
            DirectoriesDiffService.DefaultContext, Patterns, false,
            _ => { }, (_, _, _, _) => { },
            (t, mod, isOld, cur, total) => events.Enqueue((mod, isOld, cur, total)),
            (_, _) => { }, (_, _) => { },
            CancellationToken.None);

        var list = events.ToList();

        // Изменённый модуль: обе стороны прочли все хешируемые файлы до конца
        var alpha = list.Where(e => e.Mod == "alpha").ToList();
        Assert.NotEmpty(alpha);
        var oldLast = alpha.Last(e => e.IsOld);
        var newLast = alpha.Last(e => !e.IsOld);
        Assert.Equal(oldLast.Total, newLast.Total); // стороны симметричны: M у обеих
        Assert.Equal(oldLast.Total, oldLast.Cur);
        Assert.Equal(newLast.Total, newLast.Cur);
        Assert.Equal(2, oldLast.Total);             // a.txt + c.txt с каждой стороны

        // Новый модуль (только NEW): классификация без чтения - событий сторон нет
        Assert.DoesNotContain(list, e => e.Mod == "beta");
    }

    /// <summary>Стресс-регрессия гонки публикации прогресса (ловилась без
    /// атомарности «решение+постановка в очередь»): события сторон обязаны
    /// приходить монотонно, последнее событие каждой стороны - полное M/M.</summary>
    [Fact]
    public async Task RunModulesAsync_SideProgressMonotonicStress()
    {
        var report = new List<string>();
        for (int iter = 0; iter < 150 && report.Count == 0; iter++)
        {
            var root = Path.Combine(_dir, $"it{iter}");
            Directory.CreateDirectory(Path.Combine(root, "mold", "alpha"));
            Directory.CreateDirectory(Path.Combine(root, "mnew", "alpha"));
            Directory.CreateDirectory(Path.Combine(root, "mnew", "beta"));
            File.WriteAllText(Path.Combine(root, "mold", "alpha", "a.txt"), "1\n");
            File.WriteAllText(Path.Combine(root, "mnew", "alpha", "a.txt"), "2\n");
            File.WriteAllText(Path.Combine(root, "mold", "alpha", "c.txt"), "same\n");
            File.WriteAllText(Path.Combine(root, "mnew", "alpha", "c.txt"), "same\n");
            File.WriteAllText(Path.Combine(root, "mnew", "beta", "b.txt"), "1\n");

            var events = new System.Collections.Concurrent.ConcurrentQueue<string>();
            var modules = DirectoriesDiffService.DiscoverModules(
                Path.Combine(root, "mold"), Path.Combine(root, "mnew"));
            await DirectoriesDiffService.RunModulesAsync(
                modules,
                Path.Combine(root, "mold"), Path.Combine(root, "mnew"),
                Path.Combine(root, "mout"),
                DirectoriesDiffService.DefaultContext, Patterns, false,
                _ => { }, (_, _, _, _) => { },
                (t, mod, isOld, cur, total) => events.Enqueue(
                    $"T{t}/thr{Environment.CurrentManagedThreadId} {mod} isOld={isOld} {cur}/{total}"),
                (_, _) => { }, (_, _) => { },
                CancellationToken.None);

            var alpha = events.Where(e => e.Contains("alpha isOld")).ToList();
            // Точная семантика падающего теста: Last по каждой стороне
            var oldLast = alpha.LastOrDefault(e => e.Contains("alpha isOld=True"));
            var newLast = alpha.LastOrDefault(e => e.Contains("alpha isOld=False"));
            var okOld = oldLast != null && oldLast.Contains("2/2");
            var okNew = newLast != null && newLast.Contains("2/2");
            if (!okOld || !okNew)
            {
                report.Add($"iter {iter}: событий alpha {alpha.Count}, okOld={okOld}, okNew={okNew}");
                report.AddRange(alpha);
                var logPath = Path.Combine(root, "mout", "alpha", "changes.diff.log");
                if (File.Exists(logPath))
                    report.AddRange(File.ReadAllLines(logPath)
                        .Where(l => l.Contains("найдено файлов") || l.Contains("Классификация")));
                report.Add("--- все события ---");
                report.AddRange(events);
            }
        }
        Assert.True(report.Count == 0,
            "Гонка публикации прогресса: " + Environment.NewLine + string.Join(Environment.NewLine, report));
    }

    [Fact]
    public void Run_NestedDirectories_AllLevelsCompared()
    {
        // Параллельный обход дерева: файлы на глубине 1-3, включая разбор
        // регистро-различающихся подкаталогов; все уровни должны попасть в дифф
        Write(Path.Combine("old", "a.txt"), "root\n");
        Write(Path.Combine("new", "a.txt"), "root2\n"); // изменён в корне
        Write(Path.Combine("old", "sub", "deep", "x.txt"), "v1\n");
        Write(Path.Combine("new", "sub", "deep", "x.txt"), "v1\n"); // same (по хешу)
        Write(Path.Combine("old", "Sub", "m.txt"), "1\n");
        Write(Path.Combine("new", "sub", "m.txt"), "2\n");          // смена регистра папки

        var stats = DirectoriesDiffService.Run(
            Path.Combine(_dir, "old"), Path.Combine(_dir, "new"),
            Path.Combine(_dir, "changes.diff"), DirectoriesDiffService.DefaultContext,
            Array.Empty<string>());

        Assert.Equal(2, stats.Modified);  // a.txt и Sub/m.txt (→ sub/m.txt)
        Assert.Equal(0, stats.Added);
        Assert.Equal(0, stats.Deleted);
        Assert.Equal(3, stats.TotalFiles); // deep/x.txt - Same, в дифф не попадает
        var diff = File.ReadAllText(Path.Combine(_dir, "changes.diff"));
        Assert.DoesNotContain("sub/deep/x.txt", diff, StringComparison.Ordinal);
        Assert.Contains("a.txt", diff, StringComparison.Ordinal);
        Assert.Contains("sub/m.txt", diff, StringComparison.Ordinal);
    }
}
