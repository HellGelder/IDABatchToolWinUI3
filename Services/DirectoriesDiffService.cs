using System.Collections.Concurrent;
using System.Globalization;
using System.IO.Enumeration;
using System.Security.Cryptography;
using System.Text;

namespace IDABatchToolWinUI.Services;

/// <summary>Модуль модульного сравнения: подпапка OLD/NEW (одна из сторон может отсутствовать -
/// тогда модуль «удалён целиком» / «новый»). SizeBytes - оценка объёма работы (байты файлов).</summary>
public sealed record ModuleInfo(string Name, string? OldPath, string? NewPath, long SizeBytes);

/// <summary>Итог сравнения одного модуля. Kind: modified | added | deleted | unchanged | error.
/// Для unchanged папка модуля не создаётся, но Stats сохраняются (в т.ч. счётчик двоичных).</summary>
public sealed record ModuleOutcome(string Module, string Kind, DirsDiffStats? Stats, string? Error);

/// <summary>Итог модульного прогона: результаты по модулям (отсортированы по имени) и параметры.</summary>
public sealed record ModuleRunResult(IReadOnlyList<ModuleOutcome> Outcomes, int Workers, int TotalModules);

/// <summary>Итог текстового диффа двух директорий.</summary>
public sealed record DirsDiffStats(
    int Modified, int Added, int Deleted, int Binary, int Errors, int Unchanged,
    int TotalFiles, string OutPath, string LogPath, long SizeBytes,
    IReadOnlyList<string> ErrorDetails, IReadOnlyList<string> BinaryFiles)
{
    public bool HasErrors => Errors > 0;
}

/// <summary>
/// Текстовый дифф двух папок с исходниками - нативный порт diff_gui.py
/// (исполнение 1): рекурсивный обход с glob-исключениями, sniff бинарности
/// по нулевому байту, нормализация EOL и единый unified diff в стиле
/// «git diff --no-index --no-prefix» в один файл + журнал &lt;файл&gt;.log.
/// Предварительная проверка - контрольные суммы SHA-256: файлы с равными
/// хешами отсекаются без декодирования, пофайловый дифф получает только
/// реальные различия. Внутренний алгоритм - Myers O(ND): расстояние
/// редактирования выше MaxEditDistance (почти полностью переписанный
/// огромный файл) отдаётся одним блоком замены - вывод остаётся корректным
/// unified diff.
/// </summary>
public static class DirectoriesDiffService
{
    public const string DefaultExcludes =
        ".git, .svn, __pycache__, *.pyc, .venv, venv, node_modules, .idea, .vscode, dist, build, *.log";

    /// <summary>Контекст по умолчанию: 3 неизменённые строки вокруг изменений (unified diff).</summary>
    public const int DefaultContext = 3;

    /// <summary>
    /// «Полный дифф»: контекст, заведомо накрывающий файл целиком - в дифф
    /// пишутся все строки. Верхний предел подобран так, чтобы 2*n в AppendHunks
    /// не переполнялся; реальных файлов длиннее не бывает.
    /// </summary>
    public const int FullContext = int.MaxValue / 4;

    private const int BinarySniffBytes = 8192;
    private const int MaxEditDistance = 2048;

    private static readonly ConcurrentDictionary<string, System.Text.RegularExpressions.Regex>
        GlobCache = new();

    /// <summary>Список исключений «a, *.b, c» → очищенные шаблоны в нижнем регистре.</summary>
    public static List<string> ParsePatterns(string raw) =>
        raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
           .Select(p => p.ToLowerInvariant())
           .ToList();

    /// <summary>
    /// Сравнивает две директории и пишет единый дифф. Бросает
    /// OperationCanceledException при отмене. Лог-колбэк получает готовые
    /// строки (они же пишутся в &lt;outPath&gt;.log), прогресс - (cur, total, rel).
    /// При skipBinary файлы, распознанные как двоичные, не попадают в дифф
    /// (учитываются только в статистике и журнале) - остаются текстовые файлы.
    /// hashWorkers - степень параллелизма хеширования (0 = авто по числу ядер);
    /// модульный режим делит ядра между воркерами модулей (см. ModuleHashWorkers).
    /// sideProgress - раздельный прогресс сторон хеширования (isOld, готово, всего);
    /// модульный режим передаёт его для подкарточек «Поток 1 (OLD) / Поток 2 (NEW)».
    /// </summary>
    public static DirsDiffStats Run(
        string oldDir, string newDir, string outPath, int context,
        IReadOnlyList<string> patterns,
        Action<string>? log = null,
        Action<int, int, string>? progress = null,
        CancellationToken ct = default,
        bool skipBinary = false,
        int hashWorkers = 0,
        Action<bool, int, int>? sideProgress = null)
    {
        var started = System.Diagnostics.Stopwatch.StartNew();
        var logLines = new List<string>();

        void L(string level, string msg)
        {
            var line = $"{DateTime.Now:HH:mm:ss.fff} [{level}] {msg}";
            logLines.Add(line);
            log?.Invoke(line);
        }

        L("INFO", "Старт генерации диффа");
        L("INFO", $"OLD: {oldDir}");
        L("INFO", $"NEW: {newDir}");
        L("INFO", $"Результат: {outPath}");
        L("INFO", "Исключения: " + (patterns.Count > 0 ? string.Join(", ", patterns) : "(нет)"));
        L("INFO", IsFullContext(context) ? "Полный дифф (все строки файлов)" : $"Строк контекста: {context}");

        // Пул потоков один на весь прогон стороны модуля: обход, хеширование
        int workers = hashWorkers > 0 ? hashWorkers : Math.Clamp(Environment.ProcessorCount, 1, 8);

        // Обе стороны обходятся параллельно одним пулом: подкаталоги OLD и NEW
        // делят одни и те же потоки; отсутствующая сторона даёт пустой набор
        // (модуль «новый»/«удалён целиком») без предупреждений о доступе
        var (oldFiles, newFiles, _) = CollectBoth(oldDir, newDir, patterns, L, workers, ct);

        var rels = oldFiles.Keys.Union(newFiles.Keys).OrderBy(k => k, StringComparer.Ordinal).ToList();
        int total = rels.Count;
        if (total == 0) L("WARNING", "В папках не найдено ни одного файла для сравнения!");
        L("INFO", IsFullContext(context)
            ? $"Сравнение {total} файлов (все строки файлов)"
            : $"Сравнение {total} файлов (контекст: {context} строк)");

        // Предварительная проверка: контрольные суммы (SHA-256) отсекают все
        // неизменённые файлы без декодирования содержимого - пофайловое
        // сравнение получает только реальные различия
        L("INFO", "Проверка контрольных сумм OLD/NEW (SHA-256)...");
        var kinds = Classify(rels, oldFiles, newFiles, progress, sideProgress, workers, ct);

        var modified = new List<string>();
        var added = new List<string>();
        var deleted = new List<string>();
        var binary = new List<string>();
        var errors = new List<string>();
        int unchanged = 0;

        var chunks = new List<string>();
        int changed = kinds.Count(k => k != EntryKind.Same);
        if (changed == 0)
        {
            unchanged = total;
            L("INFO", $"Классификация: {total} файлов без изменений, время {started.Elapsed.TotalSeconds:F1} с");
            L("INFO", "Контрольные суммы совпали - содержимое идентично, пофайловое сравнение пропущено");
        }
        else
        {
            L("INFO", $"Классификация: без изменений {total - changed}, для сравнения {changed}, " +
                      $"время {started.Elapsed.TotalSeconds:F1} с");
            // Изменённые файлы продолжают шкалу прогресса после классифицированных
            int baseProgress = total - changed;
            int processed = 0;
            for (int idx = 0; idx < total; idx++)
            {
                ct.ThrowIfCancellationRequested();
                if (kinds[idx] == EntryKind.Same) { unchanged++; continue; }
                var rel = rels[idx];
                var prefix = $"[{idx + 1}/{total}]";
                try
                {
                    var (kind, chunk) = ComparePair(rel,
                        oldFiles.GetValueOrDefault(rel), newFiles.GetValueOrDefault(rel),
                        kinds[idx], context);
                    if (kind == "same")
                    {
                        // Хеши разные, но текст после нормализации EOL одинаковый
                        unchanged++;
                    }
                    else switch (kind)
                    {
                        case "modified": modified.Add(rel); break;
                        case "added": added.Add(rel); break;
                        case "deleted": deleted.Add(rel); break;
                        case "binary": binary.Add(rel); break;
                    }
                    // Двоичные файлы не имеют построчного содержимого: при skipBinary
                    // в дифф они не пишутся (информация остаётся в статистике и журнале)
                    var omitted = kind == "binary" && skipBinary;
                    if (chunk != null && !omitted) chunks.Add(chunk);
                    if (kind != "same")
                        L("INFO", $"{prefix} {rel} - {KindLabel(kind)}" +
                                  $"{(omitted ? " (пропущен: только исходные коды)" : "")}");
                }
                catch (Exception exc)
                {
                    L("ERROR", $"{prefix} {rel} - ОШИБКА ОБРАБОТКИ: {exc.Message}");
                    errors.Add($"{rel}: {exc.Message}");
                }
                progress?.Invoke(baseProgress + ++processed, total, rel);
            }
        }

        var sb = new StringBuilder();
        sb.Append(string.Join("\n\n", chunks));
        if (chunks.Count > 0) sb.Append('\n');
        File.WriteAllText(outPath, sb.ToString(), new UTF8Encoding(false));

        var logPath = outPath + ".log";
        L("INFO", $"Дифф записан: {outPath} ({new FileInfo(outPath).Length / 1024f:F1} КБ), " +
                  $"время: {started.Elapsed.TotalSeconds:F1} с");
        File.WriteAllLines(logPath, logLines, new UTF8Encoding(false));

        return new DirsDiffStats(
            modified.Count, added.Count, deleted.Count, binary.Count, errors.Count, unchanged,
            total, outPath, logPath, new FileInfo(outPath).Length, errors, binary);
    }

    /// <summary>Итоговая сводка для диалога и журнала (аналог summarize()).</summary>
    public static string[] Summarize(DirsDiffStats s)
    {
        var lines = new List<string>
        {
            $"Изменённых файлов: {s.Modified}",
            $"Новых файлов:      {s.Added}",
            $"Удалённых файлов:  {s.Deleted}",
            $"Ошибок:            {s.Errors}",
            $"Файл диффа: {s.OutPath} ({s.SizeBytes / 1024f:F1} КБ)",
            $"Журнал: {s.LogPath}",
        };
        if (s.ErrorDetails.Count > 0)
        {
            lines.Add("Ошибки (подробности - в журнале):");
            lines.AddRange(s.ErrorDetails.Take(10).Select(e => "  - " + e));
        }
        return lines.ToArray();
    }

    private static string KindLabel(string kind) => kind switch
    {
        "modified" => "изменён",
        "added" => "новый файл",
        "deleted" => "удалён",
        "binary" => "двоичный",
        _ => kind,
    };

    // ───────────────────── обход директорий ─────────────────────

    /// <summary>
    /// Опции перечисления для обхода: одна операция на каталог вместо
    /// GetDirectories + GetFiles, скрытые/системные не пропускаются
    /// (AttributesToSkip = 0), недоступные каталоги дают исключение - ловим
    /// и пишем WARNING, не прерывая обход остального.
    /// </summary>
    private static readonly EnumerationOptions WalkOptions = new()
    {
        AttributesToSkip = 0,
        IgnoreInaccessible = false,
        RecurseSubdirectories = false,
        ReturnSpecialDirectories = false,
    };

    /// <summary>
    /// Обход обеих сторон одним пулом потоков. Очередь - тройки (сторона,
    /// каталог, rel-префикс); каждый каталог сканируется одной операцией
    /// EnumerateFileSystemInfos, найденные подкаталоги возвращаются в общую
    /// очередь. Учёт незавершённых через Interlocked: элемент держит кредит
    /// с момента постановки до конца обработки, поток выходит только когда
    /// очередь пуста и кредитов нет - значит, пополнить её некому. Точки
    /// повторной обработки (junction/symlink-каталоги) не обходятся - защита
    /// от циклов; symlink-файлы учитываются как обычные файлы. Файлы
    /// накапливаются в локальных словарях потоков и сливаются в конце -
    /// без блокировок на каждый файл; ключи - относительные пути в нижнем
    /// регистре (порядок вставки не важен, rels позже сортируются).
    /// </summary>
    private static (Dictionary<string, string> oldFiles, Dictionary<string, string> newFiles, int excluded)
        CollectBoth(string oldDir, string newDir, IReadOnlyList<string> patterns,
            Action<string, string> log, int workers, CancellationToken ct)
    {
        bool hasOld = Directory.Exists(oldDir);
        bool hasNew = Directory.Exists(newDir);
        if (!hasOld) log("INFO", $"OLD отсутствует: {oldDir}");
        if (!hasNew) log("INFO", $"NEW отсутствует: {newDir}");
        if (!hasOld && !hasNew)
            return (new Dictionary<string, string>(StringComparer.Ordinal),
                    new Dictionary<string, string>(StringComparer.Ordinal), 0);
        if (hasOld) log("INFO", $"Обход папки OLD: {oldDir}");
        if (hasNew) log("INFO", $"Обход папки NEW: {newDir}");

        var queue = new ConcurrentQueue<(int Side, string Dir, string RelPrefix)>();
        int pending = 0;
        var warnings = new ConcurrentQueue<string>();
        var localDicts = new Dictionary<string, string>[workers][];
        var excludedCounts = new int[workers][];
        for (int t = 0; t < workers; t++)
        {
            localDicts[t] = new[] { new Dictionary<string, string>(StringComparer.Ordinal),
                                    new Dictionary<string, string>(StringComparer.Ordinal) };
            excludedCounts[t] = new[] { 0, 0 };
        }

        void Enqueue(int side, string dir, string relPrefix)
        {
            Interlocked.Increment(ref pending);
            queue.Enqueue((side, dir, relPrefix));
        }

        if (hasOld) Enqueue(0, oldDir, "");
        if (hasNew) Enqueue(1, newDir, "");

        void Worker(int t)
        {
            var local = localDicts[t];
            var excludedLocal = excludedCounts[t];
            while (true)
            {
                if (queue.TryDequeue(out var item))
                {
                    var (side, dir, relPrefix) = item;
                    var files = local[side];
                    try
                    {
                        foreach (var entry in new DirectoryInfo(dir).EnumerateFileSystemInfos("*", WalkOptions))
                        {
                            ct.ThrowIfCancellationRequested();
                            var name = entry.Name;
                            var rel = relPrefix.Length == 0 ? name : relPrefix + "/" + name;
                            var attr = entry.Attributes;
                            if ((attr & FileAttributes.Directory) != 0)
                            {
                                if (IsExcluded(rel, patterns)) { excludedLocal[side]++; continue; }
                                if ((attr & FileAttributes.ReparsePoint) != 0)
                                    warnings.Enqueue($"Обход: точка повторной обработки не обходится: {entry.FullName}");
                                else
                                    Enqueue(side, entry.FullName, rel);
                            }
                            else
                            {
                                if (IsExcluded(rel, patterns)) { excludedLocal[side]++; continue; }
                                // Ключ в нижнем регистре: пара OLD/NEW сопоставляется
                                // без учёта регистра (на Windows FS два имени одного
                                // файла невозможны)
                                files[rel.ToLowerInvariant()] = entry.FullName;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        warnings.Enqueue($"Обход: нет доступа к «{dir}»: {e.Message}");
                    }
                    Interlocked.Decrement(ref pending);
                }
                else if (Interlocked.CompareExchange(ref pending, 0, 0) == 0)
                {
                    return; // очередь пуста и ничто не может её пополнить
                }
            }
        }

        Parallel.For(0, workers, new ParallelOptions { CancellationToken = ct }, Worker);

        foreach (var w in warnings) log("WARNING", w);

        var oldFiles = new Dictionary<string, string>(StringComparer.Ordinal);
        var newFiles = new Dictionary<string, string>(StringComparer.Ordinal);
        int excludedOld = 0, excludedNew = 0;
        for (int t = 0; t < workers; t++)
        {
            foreach (var (key, value) in localDicts[t][0]) oldFiles[key] = value;
            foreach (var (key, value) in localDicts[t][1]) newFiles[key] = value;
            excludedOld += excludedCounts[t][0];
            excludedNew += excludedCounts[t][1];
        }
        if (hasOld) log("INFO", $"OLD: найдено файлов {oldFiles.Count}, пропущено по исключениям {excludedOld}");
        if (hasNew) log("INFO", $"NEW: найдено файлов {newFiles.Count}, пропущено по исключениям {excludedNew}");
        return (oldFiles, newFiles, excludedOld + excludedNew);
    }

    /// <summary>Итог классификации rel-пути по размерам и SHA-256, до чтения
    /// содержимого: Same - содержимое совпало (в т.ч. пара бинарников);
    /// Candidate - требуется содержательное сравнение в фазе диффа (размеры
    /// или байты различаются, для бинарности решение по sniff при загрузке);
    /// BinaryDiffer - заведомо различающиеся бинарники или бинарник против
    /// текста; Added/Deleted - файл только с одной стороны.</summary>
    private enum EntryKind : byte { Same, Candidate, BinaryDiffer, Added, Deleted }

    /// <summary>
    /// Классификация всех rel-путей по размерам и SHA-256 (потоковое
    /// хеширование, буфер на поток). Файлы с равными хешами получают Same без
    /// декодирования - это заменяет прежнюю побайтовую проверку «папки
    /// идентичны целиком», которая выбрасывала работу при первом расхождении.
    /// Хеширование разделено по сторонам OLD/NEW: первые потоки берут очередь
    /// OLD, остальные - NEW («поток 1 - OLD, поток 2 - NEW»), опустевшая
    /// сторона добирается чужими потоками. Файл классифицируется вторым
    /// завершителем обеих сторон (синхронизация через полный барьер
    /// Interlocked) либо сразу решается без чтения (файл только с одной
    /// стороны, разный размер, недоступные метаданные). Прогресс монотонный:
    /// cur = готово - изменено, часть шкалы изменённых резервируется фазе
    /// диффа; sideProgress даёт раздельный по-сторонний прогресс для
    /// подкарточек «Поток 1 (OLD) / Поток 2 (NEW)». Ошибки доступа не
    /// прерывают прогон: файл уходит в Candidate, и фаза диффа повторит
    /// попытку уже с попаданием в статистику ошибок.
    /// </summary>
    private static EntryKind[] Classify(
        List<string> rels,
        Dictionary<string, string> oldFiles,
        Dictionary<string, string> newFiles,
        Action<int, int, string>? progress,
        Action<bool, int, int>? sideProgress,
        int workers,
        CancellationToken ct)
    {
        int total = rels.Count;
        var kinds = new EntryKind[total];

        // Счётчики «готово/изменено» упакованы в один long и наращиваются
        // ОДНИМ Interlocked.Add - пара читается атомарно, без рассогласования
        // между done и changed. Публикация прогресса - под замком и только
        // строго возрастающим значением: порядок вызовов из параллельных
        // потоков не совпадает с порядком инкрементов, и монотонность должна
        // гарантироваться ДО постановки в очередь потребителя (проверка вне
        // замка оставляет окно между решением и публикацией - ловилось
        // стресс-тестом: 2/2 уходит в очередь раньше 1/2)
        long stateBits = 0;
        var progressGate = new object();
        int reported = 0;

        void Decide(int i, EntryKind kind)
        {
            kinds[i] = kind;
            long delta = (1L << 32) | (kind != EntryKind.Same ? 1L : 0L);
            long state = Interlocked.Add(ref stateBits, delta);
            int doneNow = (int)(state >> 32);
            int changedNow = (int)(state & 0xFFFFFFFFL);
            int cur = doneNow - changedNow;
            lock (progressGate)
            {
                if (reported < cur)
                {
                    reported = cur;
                    progress?.Invoke(cur, total, rels[i]);
                }
            }
        }

        // Предварительный проход без чтения содержимого: существование и
        // размеры. Решённые файлы сразу попадают в статистику, хешируемые
        // (одинаковый размер с обеих сторон) - в очереди сторон
        var hashable = new List<int>();
        for (int i = 0; i < total; i++)
        {
            ct.ThrowIfCancellationRequested();
            var rel = rels[i];
            var oldPath = oldFiles.GetValueOrDefault(rel);
            var newPath = newFiles.GetValueOrDefault(rel);
            if (oldPath == null) { Decide(i, EntryKind.Added); continue; }
            if (newPath == null) { Decide(i, EntryKind.Deleted); continue; }
            long oldLen, newLen;
            try
            {
                oldLen = new FileInfo(oldPath).Length;
                newLen = new FileInfo(newPath).Length;
            }
            catch
            {
                Decide(i, EntryKind.Candidate); // метаданные недоступны - решит фаза диффа
                continue;
            }
            if (oldLen != newLen) { Decide(i, EntryKind.Candidate); continue; }
            hashable.Add(i);
        }

        int m = hashable.Count;
        if (m > 0)
        {
            var oldSide = new (bool bin, byte[]? hash)[m];
            var newSide = new (bool bin, byte[]? hash)[m];
            var sideState = new int[m]; // число прочитанных сторон файла: 0..2
            int oldCursor = 0, newCursor = 0, oldDone = 0, newDone = 0;
            var sideReported = new int[2]; // опубликованный максимум: [0]=OLD, [1]=NEW

            // Половина потоков - OLD, половина - NEW (нечётное число: OLD больше
            // на одного); опустевшую свою очередь поток добирает у другой стороны
            int oldThreads = workers - workers / 2;
            var options = new ParallelOptions
            {
                CancellationToken = ct,
                MaxDegreeOfParallelism = workers,
            };

            // p - позиция в hashable (индекс массивов сторон), rel-индекс - hashable[p]
            void ReadSide(int p, bool isOld)
            {
                // Обе стороны существуют (файл попал в hashable): путь есть
                var rel = rels[hashable[p]];
                string path = isOld ? oldFiles[rel] : newFiles[rel];
                (bool bin, byte[]? hash) res;
                try
                {
                    var (b, h) = HashFile(path);
                    res = (b, h);
                }
                catch
                {
                    res = (false, null); // файл исчез/заблокирован - решит фаза диффа
                }
                if (isOld) oldSide[p] = res; else newSide[p] = res;
                int doneSide = isOld ? Interlocked.Increment(ref oldDone)
                                     : Interlocked.Increment(ref newDone);
                // Публикация под тем же замком, что и общий прогресс: решение
                // «публиковать ли» и постановка в очередь атомарны, порядок
                // событий в потребителе строго монотонный по каждой стороне
                lock (progressGate)
                {
                    var slot = isOld ? 0 : 1;
                    if (sideReported[slot] < doneSide)
                    {
                        sideReported[slot] = doneSide;
                        sideProgress?.Invoke(isOld, doneSide, m);
                    }
                }
            }

            void Worker(int t)
            {
                bool home = t < oldThreads;
                ref int ownCur = ref home ? ref oldCursor : ref newCursor;
                ref int otherCur = ref home ? ref newCursor : ref oldCursor;
                while (true)
                {
                    int k = Interlocked.Increment(ref ownCur);
                    bool side = home;
                    if (k > m)
                    {
                        // Своя сторона исчерпана - помочь другой; обе пусты - выход
                        k = Interlocked.Increment(ref otherCur);
                        if (k > m) return;
                        side = !home;
                    }
                    ct.ThrowIfCancellationRequested();
                    int p = k - 1;
                    ReadSide(p, side);
                    // Второй завершитель обеих сторон сравнивает хеши: полные
                    // барьеры Interlocked гарантируют видимость записи первой
                    // стороны (запись до инкремента, чтение после своего)
                    if (Interlocked.Increment(ref sideState[p]) == 2)
                    {
                        var a = oldSide[p];
                        var b = newSide[p];
                        EntryKind kind;
                        if (a.hash == null || b.hash == null)
                            kind = EntryKind.Candidate; // ошибка чтения стороны
                        else if (a.hash.AsSpan().SequenceEqual(b.hash))
                            kind = EntryKind.Same; // байты равны - в т.ч. пара бинарников
                        else if (a.bin || b.bin)
                            kind = EntryKind.BinaryDiffer; // бинарники или бинарник против текста
                        else
                            kind = EntryKind.Candidate; // оба текста, байты различаются
                        Decide(hashable[p], kind);
                    }
                }
            }

            Parallel.For(0, workers, options, Worker);
        }
        return kinds;
    }

    [ThreadStatic] private static byte[]? HashBuffer;

    /// <summary>SHA-256 файла одним чтением (потоково, буфер на поток);
    /// бинарность - по нулевому байту в первых 8 КБ.</summary>
    private static (bool isBinary, byte[] hash) HashFile(string path)
    {
        var buffer = HashBuffer ??= new byte[1 << 16];
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var stream = File.OpenRead(path);
        bool binary = false;
        int read;
        while ((read = ReadFull(stream, buffer)) > 0)
        {
            if (!binary)
            {
                var sniff = Math.Min(read, BinarySniffBytes);
                for (int i = 0; i < sniff; i++)
                    if (buffer[i] == 0) { binary = true; break; }
            }
            hash.AppendData(buffer, 0, read);
        }
        return (binary, hash.GetHashAndReset());
    }

    /// <summary>Бинарность по нулевому байту в первых 8 КБ - читает только
    /// начало файла, не весь файл (критично для крупных бинарников).</summary>
    private static bool IsBinaryFile(string path)
    {
        var buffer = HashBuffer ??= new byte[1 << 16];
        using var stream = File.OpenRead(path);
        int read = ReadFull(stream, buffer);
        var sniff = Math.Min(read, BinarySniffBytes);
        for (int i = 0; i < sniff; i++)
            if (buffer[i] == 0) return true;
        return false;
    }

    /// <summary>Читает в буфер до его заполнения или конца потока (частичные Read склеиваются).</summary>
    private static int ReadFull(FileStream stream, byte[] buffer)
    {
        int total = 0, read;
        while (total < buffer.Length && (read = stream.Read(buffer, total, buffer.Length - total)) > 0)
            total += read;
        return total;
    }

    /// <summary>Шаблон совпадает с любым компонентом пути или с путём целиком (fnmatch).</summary>
    private static bool IsExcluded(string rel, IReadOnlyList<string> patterns)
    {
        if (patterns.Count == 0) return false;
        var lower = rel.ToLowerInvariant();
        var parts = lower.Split('/');
        foreach (var pat in patterns)
        {
            if (GlobMatch(pat, lower)) return true;
            foreach (var part in parts)
                if (GlobMatch(pat, part)) return true;
        }
        return false;
    }

    private static bool GlobMatch(string pattern, string text) =>
        GlobCache.GetOrAdd(pattern, p => new System.Text.RegularExpressions.Regex(
            "^" + System.Text.RegularExpressions.Regex.Escape(p)
                .Replace(@"\*", ".*").Replace(@"\?", ".") + "$",
            System.Text.RegularExpressions.RegexOptions.Compiled))
        .IsMatch(text);

    // ───────────────────── сравнение пары файлов ─────────────────────

    /// <summary>
    /// Содержательная обработка одного rel-пути по итогу классификации (Same
    /// сюда не попадает). BinaryDiffer - строка «Binary files differ» без
    /// чтения содержимого; Added/Deleted - sniff начала файла: бинарник
    /// отдаёт differ-строку (раньше удалённый бинарник диффовался как текст);
    /// Candidate - загрузка пары, SequenceEqual отсеивает различия только
    /// в EOL, дальше Myers/UnifiedDiff.
    /// </summary>
    private static (string kind, string? chunk) ComparePair(
        string rel, string? oldPath, string? newPath, EntryKind classified, int context)
    {
        var oldLabel = "old/" + rel;
        var newLabel = "new/" + rel;
        var head = $"diff --git {oldLabel} {newLabel}";
        var differ = $"{head}\nBinary files {oldLabel} and {newLabel} differ";

        if (classified == EntryKind.BinaryDiffer)
            return ("binary", differ);

        if (newPath == null)
        {
            if (IsBinaryFile(oldPath!)) return ("binary", differ);
            var (_, lines) = LoadFile(oldPath!);
            var body = UnifiedDiff(lines, Array.Empty<string>(), oldLabel, "/dev/null", context);
            return ("deleted", string.Join("\n",
                new[] { head, "deleted file mode 100644" }.Concat(body)));
        }

        if (oldPath == null)
        {
            if (IsBinaryFile(newPath)) return ("binary", differ);
            var (_, lines) = LoadFile(newPath);
            var body = UnifiedDiff(Array.Empty<string>(), lines, "/dev/null", newLabel, context);
            return ("added", string.Join("\n",
                new[] { head, "new file mode 100644" }.Concat(body)));
        }

        // Кандидат: если хотя бы один из пары бинарный - differ без декодирования
        if (IsBinaryFile(oldPath) || IsBinaryFile(newPath))
            return ("binary", differ);

        var (_, linesA) = LoadFile(oldPath);
        var (_, linesB) = LoadFile(newPath);
        if (linesA.SequenceEqual(linesB))
            return ("same", null);
        var body2 = UnifiedDiff(linesA, linesB, oldLabel, newLabel, context);
        return ("modified", string.Join("\n", new[] { head }.Concat(body2)));
    }

    private static (bool isBinary, string[] lines) LoadFile(string path)
    {
        var raw = File.ReadAllBytes(path);
        var sniff = Math.Min(raw.Length, BinarySniffBytes);
        for (int i = 0; i < sniff; i++)
            if (raw[i] == 0) return (true, Array.Empty<string>());

        // utf-8-sig: BOM съедается; невалидные байты → U+FFFD (как errors="replace")
        var start = raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF ? 3 : 0;
        var text = Encoding.UTF8.GetString(raw, start, raw.Length - start);
        text = text.Replace("\r\n", "\n").Replace("\r", "\n");
        return (false, SplitLines(text));
    }

    private static string[] SplitLines(string text)
    {
        if (text.Length == 0) return Array.Empty<string>();
        var parts = text.Split('\n');
        if (parts[^1].Length == 0) return parts[..^1]; // как str.splitlines()
        return parts;
    }

    // ───────────────────── unified diff ─────────────────────

    /// <summary>
    /// Unified diff двух последовательностей строк: «--- a» / «+++ b» + ханки.
    /// Пустой список, если последовательности равны (как difflib.unified_diff).
    /// </summary>
    private static List<string> UnifiedDiff(string[] a, string[] b, string aLabel, string bLabel, int n)
    {
        var ops = BuildOps(a, b);
        var result = new List<string>();
        if (!ops.Any(o => o.Kind != OpEqual)) return result;
        result.Add("--- " + aLabel);
        result.Add("+++ " + bLabel);
        AppendHunks(result, ops, a, b, n);
        return result;
    }

    private const byte OpEqual = 0, OpDelete = 1, OpInsert = 2;

    /// <summary>Операции над выровненными строками: общие префикс/суффикс + Myers в середине.</summary>
    private static List<(byte Kind, int A, int B)> BuildOps(string[] a, string[] b)
    {
        var ops = new List<(byte, int, int)>(a.Length + b.Length);

        int p = 0;
        while (p < a.Length && p < b.Length && a[p] == b[p]) p++;
        int tailA = a.Length, tailB = b.Length;
        while (tailA > p && tailB > p && a[tailA - 1] == b[tailB - 1]) { tailA--; tailB--; }

        for (int i = 0; i < p; i++) ops.Add((OpEqual, i, i));

        int midA = tailA - p, midB = tailB - p;
        if (midA > 0 || midB > 0)
        {
            // Интернирование строк середины → int-массивы для Myers.
            var map = new Dictionary<string, int>(midA + midB);
            int[] ia = MapSlice(a, p, midA), ib = MapSlice(b, p, midB);

            int[] MapSlice(string[] src, int off, int len)
            {
                var res = new int[len];
                for (int i = 0; i < len; i++)
                {
                    if (!map.TryGetValue(src[off + i], out var id)) map[src[off + i]] = id = map.Count;
                    res[i] = id;
                }
                return res;
            }

            var middle = MyersDiff(ia, ib, MaxEditDistance);
            if (middle != null)
            {
                // Для eq значимы оба индекса; у del не читается B, у insert - A.
                foreach (var (kind, ai, bi) in middle)
                    ops.Add((kind, p + ai, p + bi));
            }
            else
            {
                // Расстояние выше лимита: середина целиком как блок замены.
                for (int i = 0; i < midA; i++) ops.Add((OpDelete, p + i, p));
                for (int i = 0; i < midB; i++) ops.Add((OpInsert, tailA, p + i));
            }
        }

        for (int i = tailA; i < a.Length; i++) ops.Add((OpEqual, i, tailB + i - tailA));
        return ops;
    }

    /// <summary>
    /// Myers O(ND) с трассировкой. Возвращает операции по индексам середины
    /// (a-индекс для eq/del, b-индекс для insert) или null, если расстояние
    /// редактирования превысило maxD.
    /// </summary>
    private static List<(byte Kind, int A, int B)>? MyersDiff(int[] a, int[] b, int maxD)
    {
        int n = a.Length, m = b.Length, off = maxD;
        var v = new int[2 * maxD + 1];
        var trace = new List<int[]>(maxD + 1) { (int[])v.Clone() };
        v[off + 1] = 0;

        for (int d = 0; d <= maxD; d++)
        {
            for (int k = -d; k <= d; k += 2)
            {
                int x;
                if (k == -d || (k != d && v[off + k - 1] < v[off + k + 1]))
                    x = v[off + k + 1];          // вниз: вставка из b
                else
                    x = v[off + k - 1] + 1;      // вправо: удаление из a
                int y = x - k;
                while (x < n && y < m && a[x] == b[y]) { x++; y++; }
                v[off + k] = x;
                if (x >= n && y >= m)
                {
                    trace.Add((int[])v.Clone());
                    return Backtrack(trace, a, b, off, d);
                }
            }
            trace.Add((int[])v.Clone());
        }
        return null;
    }

    private static List<(byte Kind, int A, int B)> Backtrack(
        List<int[]> trace, int[] a, int[] b, int off, int finalD)
    {
        int x = a.Length, y = b.Length;
        var ops = new List<(byte, int, int)>();

        for (int d = finalD; d >= 0; d--)
        {
            var v = trace[d];
            int k = x - y;
            int prevK = k == -d || (k != d && v[off + k - 1] < v[off + k + 1]) ? k + 1 : k - 1;
            int prevX = v[off + prevK];
            int prevY = prevX - prevK;

            while (x > prevX && y > prevY) { x--; y--; ops.Add((OpEqual, x, y)); }
            if (d > 0)
            {
                if (x == prevX) { y--; ops.Add((OpInsert, x, y)); }  // из (prevX, prevY) вниз
                else { x--; ops.Add((OpDelete, x, y)); }             // из (prevX, prevY) вправо
            }
        }
        ops.Reverse();
        return ops;
    }

    /// <summary>Задан ли полный дифф (контекст накрывает файл целиком - все строки).</summary>
    private static bool IsFullContext(int context) => context >= FullContext;

    /// <summary>Группировка операций в ханки с контекстом n (семантика unified diff).</summary>
    private static void AppendHunks(
        List<string> output, List<(byte Kind, int A, int B)> ops, string[] a, string[] b, int n)
    {
        int count = ops.Count, i = 0;
        while (i < count)
        {
            while (i < count && ops[i].Kind == OpEqual) i++;
            if (i >= count) break;

            int first = i, last = i, j = i;
            while (j < count)
            {
                if (ops[j].Kind != OpEqual) { last = j; j++; continue; }
                int gapEnd = j;
                while (gapEnd < count && ops[gapEnd].Kind == OpEqual) gapEnd++;
                if (gapEnd < count && gapEnd - j <= 2 * n) { last = gapEnd; j = gapEnd; continue; }
                break;
            }

            int start = Math.Max(0, first - n);
            int end = Math.Min(count - 1, last + n);

            int prevA = -1, prevB = -1;
            for (int t = 0; t < start; t++)
            {
                if (ops[t].Kind != OpInsert) prevA = ops[t].A;
                if (ops[t].Kind != OpDelete) prevB = ops[t].B;
            }

            bool aSet = false, bSet = false;
            int aStart = 0, aCount = 0, bStart = 0, bCount = 0;
            for (int t = start; t <= end; t++)
            {
                var (kind, ai, bi) = ops[t];
                if (kind != OpInsert) { aCount++; if (!aSet) { aStart = ai + 1; aSet = true; } prevA = ai; }
                if (kind != OpDelete) { bCount++; if (!bSet) { bStart = bi + 1; bSet = true; } prevB = bi; }
            }
            if (!aSet) aStart = prevA + 2; // 0 строк: позиция вставки, 1-based = prevA+1 → формат вернёт prevA+1
            if (!bSet) bStart = prevB + 2;

            output.Add($"@@ -{FormatRange(aStart, aCount)} +{FormatRange(bStart, bCount)} @@");
            for (int t = start; t <= end; t++)
            {
                var (kind, ai, bi) = ops[t];
                output.Add((kind switch
                {
                    OpEqual => " " + a[ai],
                    OpDelete => "-" + a[ai],
                    _ => "+" + b[bi],
                }));
            }
            i = end + 1;
        }
    }

    /// <summary>«начало,длина»: длина 1 опускается, при 0 начало сдвигается (как difflib).</summary>
    private static string FormatRange(int start1Based, int length)
    {
        if (length == 1) return start1Based.ToString(CultureInfo.InvariantCulture);
        if (length == 0) return (start1Based - 1).ToString(CultureInfo.InvariantCulture) + ",0";
        return start1Based.ToString(CultureInfo.InvariantCulture) + "," + length.ToString(CultureInfo.InvariantCulture);
    }

    // ───────────────────── модульное сравнение ─────────────────────

    /// <summary>Есть ли в каталоге подпапки (для авто-режима «Модульного сравнения»).</summary>
    public static bool HasSubDirectories(string dir)
    {
        try { return Directory.EnumerateDirectories(dir).Any(); }
        catch { return false; }
    }

    /// <summary>
    /// Модули = подпапки первого уровня OLD/NEW, пары по имени БЕЗ УЧЁТА
    /// РЕГИСТРА: при замене ревизий имя модуля может изменить регистр, и пара
    /// не должна распадаться на «удалён + новый». Каноническое имя модуля -
    /// в нижнем регистре (выходные папки, манифест и индекс стабильны между
    /// прогонами); пути хранятся фактические, для доступа к ФС. Модуль,
    /// существующий только с одной стороны, - полноценный участник («удалён
    /// целиком»/«новый»). Размер для балансировки - суммарный объём файлов
    /// (макс. из двух сторон).
    /// </summary>
    public static List<ModuleInfo> DiscoverModules(string oldDir, string newDir)
    {
        // На одной стороне регистр в имени уникален (Windows FS): канонической
        // паре соответствует не более одного имени с каждой стороны
        var pairs = new SortedDictionary<string, (string? OldName, string? NewName)>(StringComparer.Ordinal);
        foreach (var n in SafeSubDirNames(oldDir))
        {
            var key = n.ToLowerInvariant();
            pairs[key] = (n, pairs.TryGetValue(key, out var p) ? p.NewName : null);
        }
        foreach (var n in SafeSubDirNames(newDir))
        {
            var key = n.ToLowerInvariant();
            pairs[key] = (pairs.TryGetValue(key, out var p) ? p.OldName : null, n);
        }

        var list = new List<ModuleInfo>();
        var pendingSizes = new List<(string Key, string? OldPath, string? NewPath)>();
        foreach (var (key, (oldName, newName)) in pairs)
        {
            var oldPath = oldName == null ? null : Path.Combine(oldDir, oldName);
            var newPath = newName == null ? null : Path.Combine(newDir, newName);
            pendingSizes.Add((key, oldPath, newPath));
        }

        // Размеры модулей - параллельно: SafeDirSize для крупного корпуса
        // (qt/boost) сам по себе полный обход дерева обеих сторон, и
        // последовательный перебор модулей удваивал время старта
        var sizes = new long[pendingSizes.Count];
        Parallel.For(0, pendingSizes.Count, new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount, 1, 8),
        }, i => sizes[i] = Math.Max(
            pendingSizes[i].OldPath == null ? 0 : SafeDirSize(pendingSizes[i].OldPath!),
            pendingSizes[i].NewPath == null ? 0 : SafeDirSize(pendingSizes[i].NewPath!)));

        for (int i = 0; i < pendingSizes.Count; i++)
            list.Add(new ModuleInfo(pendingSizes[i].Key, pendingSizes[i].OldPath,
                pendingSizes[i].NewPath, sizes[i]));
        return list;
    }

    private static IEnumerable<string> SafeSubDirNames(string dir)
    {
        string[] dirs;
        try { dirs = Directory.GetDirectories(dir); }
        catch { yield break; }
        foreach (var d in dirs) yield return Path.GetFileName(d);
    }

    /// <summary>Опции рекурсивного перечисления для замера размера: одна
    /// операция на каталог, данные поиска уже содержат длину файла (без
    /// extra-запроса на файл), недоступные подкаталоги молча пропускаются,
    /// точки повторной обработки не обходятся.</summary>
    private static readonly EnumerationOptions SizeOptions = new()
    {
        AttributesToSkip = FileAttributes.ReparsePoint,
        IgnoreInaccessible = true,
        RecurseSubdirectories = true,
        ReturnSpecialDirectories = false,
    };

    /// <summary>Суммарный размер файлов каталога (рекурсивно, без чтения содержимого);
    /// недоступные подкаталоги пропускаются.</summary>
    public static long SafeDirSize(string root)
    {
        long total = 0;
        try
        {
            foreach (var entry in new DirectoryInfo(root).EnumerateFileSystemInfos("*", SizeOptions))
                if (entry is FileInfo file)
                    total += file.Length;
        }
        catch { }
        return total;
    }

    private static int SafeFileCount(string dir)
    {
        try { return Directory.GetFiles(dir).Length; }
        catch { return 0; }
    }

    private static string SizeText(long bytes) =>
        bytes < 1024 * 1024 ? $"{bytes / 1024.0:F0} КБ" : $"{bytes / 1024.0 / 1024.0:F1} МБ";

    /// <summary>
    /// Аккуратное разбиение модулей на пулы: модули по убыванию размера жадно
    /// кладутся в наименее загруженный пул - внутри пула порядок тоже «крупные вперёд».
    /// </summary>
    public static List<Queue<ModuleInfo>> BuildPools(IReadOnlyList<ModuleInfo> modules, int workerCount)
    {
        var pools = Enumerable.Range(0, workerCount).Select(_ => new Queue<ModuleInfo>()).ToList();
        var totals = new long[workerCount];
        foreach (var m in modules.OrderByDescending(m => m.SizeBytes).ThenBy(m => m.Name, StringComparer.Ordinal))
        {
            int min = 0;
            for (int k = 1; k < workerCount; k++)
                if (totals[k] < totals[min]) min = k;
            pools[min].Enqueue(m);
            totals[min] += m.SizeBytes;
        }
        return pools;
    }

    /// <summary>Потоки хеширования одного модуля: логические ядра делятся на
    /// воркеров модулей, потолок 8. Назначение - занять ядра, когда модулей
    /// мало (qt/boost), без переуплотнения при многих модулях: 4 воркера на
    /// 8-поточной машине дают 2 потока хеширования на модуль, 1 воркер - до 8.</summary>
    internal static int ModuleHashWorkers(int logicalCores, int moduleWorkers) =>
        Math.Clamp(logicalCores / Math.Max(1, moduleWorkers), 1, 8);

    /// <summary>
    /// Модульное сравнение: min(4, модулей) воркеров, у каждого свой пул (см. BuildPools).
    /// Воркер обрабатывает только свой пул; когда пул опустел, под замком атомарно
    /// забирает следующий непроизведённый модуль из любого пула - освободившиеся
    /// потоки делят остаток, модуль не обрабатывается дважды. Модуль, изменившийся
    /// только двоичными файлами при skipBinary, считается «без изменений».
    /// Хеширование внутри модуля - ModuleHashWorkers потоков: логические ядра
    /// делятся на воркеров (4 воркера на 8-поточной машине = 2 потока на модуль).
    /// </summary>
    /// <param name="log">Готовая строка для журнала страницы (префиксы [Я№][модуль] ставятся здесь).</param>
    /// <param name="progress">(поток, модуль, cur, total) - прогресс по файлам для карточки ядра.</param>
    /// <param name="sideProgress">(поток, модуль, isOld, cur, total) - раздельный прогресс
    /// сторон хеширования для подкарточек «Поток 1 (OLD) / Поток 2 (NEW)».</param>
    /// <param name="threadModule">(поток, модуль | null) - карточка: текущий модуль / ядро свободно.</param>
    /// <param name="moduleDone">(готово, всего) - счётчик завершённых модулей.</param>
    public static async Task<ModuleRunResult> RunModulesAsync(
        IReadOnlyList<ModuleInfo> modules, string oldDir, string newDir, string outDir,
        int context, IReadOnlyList<string> patterns, bool skipBinary,
        Action<string> log,
        Action<int, string, int, int> progress,
        Action<int, string, bool, int, int> sideProgress,
        Action<int, string?> threadModule,
        Action<int, int> moduleDone,
        CancellationToken ct)
    {
        if (modules.Count == 0)
            return new ModuleRunResult(Array.Empty<ModuleOutcome>(), 0, 0);

        int workers = Math.Min(4, modules.Count);
        int hashThreads = ModuleHashWorkers(Environment.ProcessorCount, workers);
        int total = modules.Count;
        var started = System.Diagnostics.Stopwatch.StartNew();

        var rootFiles = SafeFileCount(oldDir) + SafeFileCount(newDir);
        if (rootFiles > 0)
            log($"Файлов в корне OLD/NEW (вне подпапок-модулей): {rootFiles} - не сравниваются");

        var pools = BuildPools(modules, workers);
        log($"Ядер: {workers}; хеширование: {hashThreads} потоков на модуль (OLD/NEW); распределение: " +
            string.Join(", ", pools.Select((p, i) => $"Я{i + 1} - {p.Count} мод. / {SizeText(p.Sum(m => m.SizeBytes))}")));

        var queues = pools.Select(p => new ConcurrentQueue<ModuleInfo>(p)).ToArray();
        var outcomes = new ConcurrentBag<ModuleOutcome>();
        var gate = new object();
        int done = 0;

        void Worker(int t)
        {
            while (true)
            {
                ct.ThrowIfCancellationRequested();

                ModuleInfo? mod = null;
                if (!queues[t].TryDequeue(out mod))
                {
                    // Свой пул пуст: под замком забираем первый непроизведённый
                    // модуль из любого пула - атомарно, без дублей
                    lock (gate)
                    {
                        foreach (var q in queues)
                            if (q.TryDequeue(out mod)) break;
                    }
                }
                if (mod == null) break; // все модули распределены и обработаны

                threadModule(t, mod.Name);
                log($"[Я{t + 1}][{mod.Name}] старт, размер {SizeText(mod.SizeBytes)}");

                var moduleOutDir = Path.Combine(outDir, mod.Name);
                Directory.CreateDirectory(moduleOutDir);
                var diffPath = Path.Combine(moduleOutDir, "changes.diff");
                try
                {
                    var stats = Run(
                        mod.OldPath ?? Path.Combine(oldDir, mod.Name),
                        mod.NewPath ?? Path.Combine(newDir, mod.Name),
                        diffPath, context, patterns,
                        // В UI-журнал - только предупреждения и ошибки: полный журнал
                        // по модулю Run пишет сам в changes.diff.log, а пофайловый INFO
                        // в UI тоннами строк вешает интерфейс (см. FlushGitUiUpdates)
                        line =>
                        {
                            if (line.Contains("[WARNING]") || line.Contains("[ERROR]"))
                                log($"[Я{t + 1}][{mod.Name}] {line}");
                        },
                        (cur, tot, _) => progress(t, mod.Name, cur, tot),
                        // Хеширование делит ядра между воркерами модулей: при
                        // многих модулях - по 1 потоку, при малом числе крупных
                        // (qt/boost) - простаивающие ядра заняты внутри модуля
                        ct, skipBinary, hashWorkers: hashThreads,
                        (isOld, cur, tot) => sideProgress(t, mod.Name, isOld, cur, tot));

                    // Текстовые изменения определяют «есть ли что показать»:
                    // модуль, изменившийся только пропущенными двоичными, - без изменений
                    var textChanges = stats.Modified + stats.Added + stats.Deleted;
                    string kind = mod.OldPath == null ? "added"
                        : mod.NewPath == null ? "deleted"
                        : textChanges == 0 ? "unchanged"
                        : "modified";
                    if (kind == "unchanged")
                    {
                        TryDeleteDir(moduleOutDir);
                        log($"[T{t + 1}][{mod.Name}] без изменений");
                    }
                    else
                    {
                        log($"[T{t + 1}][{mod.Name}] готово: измен. {stats.Modified}, новых {stats.Added}, " +
                            $"удал. {stats.Deleted}, двоич. {stats.Binary}" +
                            (stats.HasErrors ? $", ОШИБОК: {stats.Errors}" : ""));
                    }
                    outcomes.Add(new ModuleOutcome(mod.Name, kind, stats, null));
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    log($"[T{t + 1}][{mod.Name}] ОШИБКА: {ex.GetType().Name}: {ex.Message} (HResult 0x{ex.HResult:X8})");
                    outcomes.Add(new ModuleOutcome(mod.Name, "error", null, ex.Message));
                }
                moduleDone(Interlocked.Increment(ref done), total);
            }
            threadModule(t, null);
        }

        var tasks = Enumerable.Range(0, workers).Select(t => Task.Run(() => Worker(t))).ToArray();
        try
        {
            await Task.WhenAll(tasks);
        }
        catch (OperationCanceledException)
        {
            throw;
        }

        started.Stop();
        log($"Модульное сравнение завершено за {started.Elapsed.TotalSeconds:F1} с: модулей {total}, потоков {workers}");
        return new ModuleRunResult(
            outcomes.OrderBy(o => o.Module, StringComparer.Ordinal).ToList(), workers, total);
    }

    private static void TryDeleteDir(string dir)
    {
        try { Directory.Delete(dir, recursive: true); } catch { }
    }
}
