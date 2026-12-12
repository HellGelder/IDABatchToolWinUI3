using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using IDABatchToolWinUI.Services;
using IDABatchToolWinUI.Workers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace IDABatchToolWinUI.Pages;

/// <summary>
/// Страница «Конфигурация» - аналог SettingsPage из исполнения 1 (Qt).
/// </summary>
public sealed partial class SettingsPage : Page
{
    private readonly IConfigStore _store;
    private AppConfig _cfg;

    public SettingsPage(IConfigStore store)
    {
        InitializeComponent();
        _store = store;
        _cfg = _store.Current;
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        BrowseIdaButton.Click += (_, _) => UiDialogs.PickFileAsync(IdatPathTextBox, ".exe").SafeFireAndForget("Settings.BrowseIda");
        AutoIdaButton.Click += (_, _) => RunSafe(AutoDetectIdaAsync());
        BrowseBindiffButton.Click += (_, _) => UiDialogs.PickFileAsync(BindiffPathTextBox, ".exe").SafeFireAndForget("Settings.BrowseBindiff");
        AutoBindiffButton.Click += (_, _) => RunSafe(AutoDetectBindiffAsync());
        SaveSettingsButton.Click += (_, _) => RunSafe(SaveSettingsAsync(showMessage: true));
        CheckUtilsButton.Click += (_, _) => RunSafe(CheckUtilitiesAsync());

        ThemeLightButton.Click += (_, _) => SwitchTheme("light");
        ThemeDarkButton.Click += (_, _) => SwitchTheme("dark");

        CheckManPagesButton.Click += (_, _) => RunSafe(CheckManPagesAsync(showPopup: true));

        // Пакеты IDAPython: единоразовая фоновая проверка при первом открытии
        // вкладки; результат - инфобар-ворнинг с pip-командой (если чего-то нет).
        StartIdaPackagesCheck();

        // Актуальность версии: результат может прийти уже после открытия
        // вкладки - подписываемся и показываем то, что известно сейчас.
        VersionCheckState.Changed += OnVersionCheckChanged;
        Unloaded += (_, _) => VersionCheckState.Changed -= OnVersionCheckChanged;
        ApplyVersionState();

        LoadToUi();
    }

    private void OnVersionCheckChanged()
    {
        // Событие приходит из фонового потока - инфобар трогаем в UI-потоке.
        DispatcherQueue.TryEnqueue(ApplyVersionState);
    }

    private void ApplyVersionState()
    {
        var result = VersionCheckState.Result;
        if (result == null)
        {
            // Проверка ещё идёт - инфобар не показываем.
            VersionInfoBar.IsOpen = false;
            return;
        }

        VersionInfoBar.IsOpen = true;
        if (!result.Succeeded)
        {
            // Нейтральный инфобар: отсутствие сети не мешает работе.
            VersionInfoBar.Severity = InfoBarSeverity.Informational;
            VersionInfoBar.Title = "Версия не проверена";
            VersionInfoBar.Message =
                "Не удалось проверить актуальность версии. " +
                (string.IsNullOrWhiteSpace(result.Error) ? "" : result.Error);
        }
        else if (result.IsOutdated)
        {
            VersionInfoBar.Severity = InfoBarSeverity.Warning;
            VersionInfoBar.Title = "Доступна новая версия";
            VersionInfoBar.Message =
                $"Установлена версия {result.CurrentVersion}, " +
                $"актуальная - {result.LatestVersion}.";
        }
        else
        {
            VersionInfoBar.Severity = InfoBarSeverity.Success;
            VersionInfoBar.Title = "Актуальная версия";
            VersionInfoBar.Message =
                $"Установлена актуальная версия {result.CurrentVersion}.";
        }

        // Пользователь видит сообщение - значок «непрочитано» больше не нужен.
        VersionCheckState.MarkRead();
    }

    private void LoadToUi()
    {
        IdatPathTextBox.Text = _cfg.IdaExecutable;
        BindiffPathTextBox.Text = _cfg.BindiffExecutable;
        var isDark = _cfg.Theme == "dark";
        ThemeLightButton.IsChecked = !isDark;
        ThemeDarkButton.IsChecked = isDark;

        // Встроенная документация поставляется с приложением - статус можно
        // показывать сразу, без сохранения настроек.
        CheckManPagesAsync().SafeFireAndForget("Settings.CheckManPages");
    }

    private void SwitchTheme(string theme)
    {
        _cfg.Theme = theme;
        ThemeLightButton.IsChecked = theme == "light";
        ThemeDarkButton.IsChecked = theme == "dark";
        // Store.Changed доходит до MainWindow - тема применится без перезапуска.
        _store.Save(_cfg);
        ThemeHelper.Apply(UiDialogs.MainWindow, theme);
    }

    private async Task SaveSettingsAsync(bool showMessage)
    {
        _cfg.IdaExecutable = string.IsNullOrWhiteSpace(IdatPathTextBox.Text) ? "idat.exe" : IdatPathTextBox.Text.Trim();
        _cfg.BindiffExecutable = string.IsNullOrWhiteSpace(BindiffPathTextBox.Text) ? "bindiff.exe" : BindiffPathTextBox.Text.Trim();
        try
        {
            _store.Save(_cfg);
            if (showMessage) await UiDialogs.InfoAsync("Успех", "Настройки сохранены.");
        }
        catch (Exception ex)
        {
            await UiDialogs.WarnAsync("Ошибка", $"Не удалось сохранить конфиг:\n{ex.Message}");
        }
    }

    private async Task AutoDetectIdaAsync()
    {
        var found = ToolLocator.GetIdaExecutable(_cfg);
        if (string.IsNullOrEmpty(found) || !File.Exists(found))
        {
            await UiDialogs.InfoAsync("Не найдено",
                "Не удалось автоматически найти idat.\nПроверьте PATH или укажите путь вручную.");
            return;
        }
        IdatPathTextBox.Text = found;
        await UiDialogs.InfoAsync("Найдено", $"IDAT найден:\n{found}");
    }

    private async Task AutoDetectBindiffAsync()
    {
        var found = ToolLocator.GetBindiffExecutable(_cfg);
        if (string.IsNullOrEmpty(found) || !File.Exists(found))
        {
            await UiDialogs.InfoAsync("Не найдено",
                "Не удалось автоматически найти bindiff.\nПроверьте PATH или поместите файл в корень проекта.");
            return;
        }
        BindiffPathTextBox.Text = found;
        await UiDialogs.InfoAsync("Найдено", $"BinDiff найден:\n{found}");
    }

    // ──────────────────────────────────────────────
    //  Проверка утилит (7z / npx)
    // ──────────────────────────────────────────────

    private async Task CheckUtilitiesAsync()
    {
        var (status7z, msg7z) = await Check7zAsync();
        SevenZIcon.Text = status7z == "ok" ? "✅" : "⚠️";
        SevenZPath.Text = msg7z;

        var (statusNpx, msgNpx) = await CheckNpxAsync();
        NpxIcon.Text = statusNpx == "ok" ? "✅" : "⚠️";
        NpxPath.Text = msgNpx;
    }

    private static Task<(string, string)> Check7zAsync() => Task.Run(() =>
    {
        // Единая цепочка поиска с ArchiveHandler (включая портативный Tools\7-Zip),
        // плюс where.exe - раньше настройка не видела портативную копию 7-Zip.
        var candidates = new List<string>();
        var found = ArchiveHandler.Find7z();
        if (found != null) candidates.Add(found);
        candidates.AddRange(AppConstants.ProgramFilesDirs.Select(pf => Path.Combine(pf, "7-Zip", "7z.exe")));
        candidates.AddRange(ResolveOnPath("7z.exe"));
        candidates.AddRange(ResolveOnPath("7za.exe"));
        foreach (var exe in candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(exe)) continue;
            try
            {
                var (code, output) = RunCaptureOutput(exe);
                if (code != 0) continue;
                var ver = "";
                foreach (var line in output.Split('\n'))
                {
                    var l = line.ToLowerInvariant();
                    if (l.Contains("version") || l.Contains("версия") || l.Contains("7-zip") || l.Contains("7za"))
                    { ver = line.Trim(); break; }
                }
                if (ver.Length > 0)
                {
                    var cut = ver.IndexOf("Copyright", StringComparison.OrdinalIgnoreCase);
                    if (cut > 0) ver = ver[..cut].Trim().TrimEnd(':').Trim();
                    return ("ok", $"{exe}  ({ver})");
                }
                return ("ok", exe);
            }
            catch { /* ищем дальше */ }
        }
        return ("error", "Не найден. Установите 7-Zip и перезапустите программу.");
    });

    private static Task<(string, string)> CheckNpxAsync() => Task.Run(() =>
    {
        var nodeCandidates = new List<string>(AppConstants.NodeCandidates);
        nodeCandidates.AddRange(ResolveOnPath("node.exe"));

        var nodeVersion = "";
        var nodeDir = "";
        foreach (var exe in nodeCandidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(exe)) continue;
            var (code, output) = RunCaptureOutput(exe, "--version");
            if (code != 0 || !IsVersion(output, allowVPrefix: true)) continue;
            nodeVersion = output;
            nodeDir = Path.GetDirectoryName(exe) ?? "";
            break;
        }
        if (nodeVersion.Length == 0)
            return ("error", "Не найден. Установите Node.js и перезапустите программу.");

        // npx ищем рядом с проверенным node и по известным путям - строго по полным путям,
        // чтобы случайный npx.cmd из рабочего каталога не маскировал системный.
        var npxCandidates = new List<string>();
        if (nodeDir.Length > 0) npxCandidates.Add(Path.Combine(nodeDir, "npx.cmd"));
        npxCandidates.AddRange(ResolveOnPath("npx.cmd"));
        npxCandidates.Add(AppConstants.NpxChocolateyCandidate);

        var npxVersion = "";
        var npxPath = "";
        var npxExit = -1;
        foreach (var exe in npxCandidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(exe)) continue;
            var (code, output) = RunCaptureOutput(exe, "--version");
            npxExit = code;
            if (code == 0 && IsVersion(output, allowVPrefix: true))
            {
                npxVersion = output;
                npxPath = exe;
                break;
            }
        }
        if (npxVersion.Length == 0)
            return ("error", npxExit < 0
                ? $"Node.js {nodeVersion} найден, но npx не найден. Переустановите Node.js."
                : $"Node.js {nodeVersion} найден, но npx не работает (код {npxExit}). Переустановите Node.js.");
        return ("ok", $"{npxPath}  (Node.js {nodeVersion}, npx {npxVersion})");
    });

    /// <summary>Запускает exe с аргументами, возвращает (код выхода, объединённый вывод).</summary>
    private static (int, string) RunCaptureOutput(string exe, params string[] args)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = exe,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Path.GetDirectoryName(exe),
            };
            foreach (var a in args) psi.ArgumentList.Add(a);
            using var proc = Process.Start(psi);
            if (proc == null) return (-1, "");
            var output = (proc.StandardOutput.ReadToEnd() + proc.StandardError.ReadToEnd()).Trim();
            if (!proc.WaitForExit(10000)) { try { proc.Kill(); } catch { } return (-1, ""); }
            return (proc.ExitCode, output);
        }
        catch { return (-1, ""); }
    }

    /// <summary>Ищет утилиту через where.exe; его рабочий каталог фиксирован на System32,
    /// чтобы «мусорный» exe из каталога приложения не маскировал системный.</summary>
    private static IEnumerable<string> ResolveOnPath(string name)
    {
        var found = new List<string>();
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = Path.Combine(Environment.SystemDirectory, "where.exe"),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                WorkingDirectory = Environment.SystemDirectory,
            };
            psi.ArgumentList.Add(name);
            using var proc = Process.Start(psi);
            if (proc == null) return found;
            var output = proc.StandardOutput.ReadToEnd();
            proc.WaitForExit(3000);
            if (proc.ExitCode == 0)
                foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    if (File.Exists(line)) found.Add(line);
        }
        catch { /* where недоступен - остались известные пути */ }
        return found;
    }

    /// <summary>Строгая проверка вывода версии: одна строка вида "11.19.0"/"v26.7.0",
    /// без стектрейсов упавшего процесса.</summary>
    private static bool IsVersion(string output, bool allowVPrefix)
    {
        if (output.Length == 0 || output.Length > 20 || output.Contains('\n')) return false;
        if (allowVPrefix && output.StartsWith('v')) output = output[1..];
        return output.Length > 0 && output.All(c => char.IsDigit(c) || c == '.') && output.Any(char.IsDigit);
    }

    // ──────────────────────────────────────────────
    //  man-pages (Linux) - встроенная документация
    // ──────────────────────────────────────────────

    private async Task CheckManPagesAsync(bool showPopup = false)
    {
        // Даём строке статуса уйти в очередь отрисовки до синхронной проверки
        await Task.Yield();
        var dbPath = AppConstants.ManpagesDbEmbedded;
        if (!File.Exists(dbPath))
        {
            ManPagesStatusText.Text =
                "Статус: встроенная база не найдена (app\\docs\\manpages.db). " +
                "Документация Linux-функций будет недоступна - пересоберите поставку.";
            if (showPopup) await ShowManPagesResultAsync(false, ManPagesStatusText.Text);
            return;
        }
        try
        {
            var (count, versions, sizeMb) = await Task.Run(() => ReadManPagesInfo(dbPath));
            ManPagesStatusText.Text =
                $"Статус: встроена - {count} функций, корпуса {versions}, {sizeMb:F1} МБ";
            if (showPopup) await ShowManPagesResultAsync(true, ManPagesStatusText.Text);
        }
        catch
        {
            ManPagesStatusText.Text = $"Статус: файл есть, но не читается ({dbPath}).";
            if (showPopup) await ShowManPagesResultAsync(false, ManPagesStatusText.Text);
        }
    }

    /// <summary>Всплывающее окно результата проверки БД man-pages: пользователь
    /// жмёт «Проверить» и ждёт явного ответа, строка статуса мала и просматривается
    /// не всегда. Автозакрытие - чтобы диалог не приходилось закрывать вручную.</summary>
    private async Task ShowManPagesResultAsync(bool ok, string message)
    {
        var dlg = new ContentDialog
        {
            Title = ok ? "БД man-pages найдена" : "БД man-pages не найдена",
            Content = message,
            CloseButtonText = "ОК",
        };
        ThemeHelper.ApplyToDialog(dlg);
        if (UiDialogs.XamlRoot != null) dlg.XamlRoot = UiDialogs.XamlRoot;
        try { await dlg.ShowAsync(); } catch { /* окно закрыто пользователем */ }
    }

    private static (long Count, string Versions, double SizeMb) ReadManPagesInfo(string dbPath)
    {
        using var conn = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath}");
        conn.Open();
        long count = 0;
        var versions = "";
        try
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM function_index";
            count = Convert.ToInt64(cmd.ExecuteScalar());
        }
        catch { /* пустая/старая БД */ }
        try
        {
            using var cmd = conn.CreateCommand();
            // Схема 2: версии корпусов лежат в meta раздельно (ru/en).
            cmd.CommandText = "SELECT key, value FROM meta WHERE key IN ('ru_version','en_version')";
            using var reader = cmd.ExecuteReader();
            var ru = "";
            var en = "";
            while (reader.Read())
            {
                var v = Convert.ToString(reader["value"]) ?? "";
                if (Convert.ToString(reader["key"]) == "ru_version") ru = v; else en = v;
            }
            versions = $"man-pages-ru {OrNA(ru)} + man-pages {OrNA(en)}";
        }
        catch { /* нет meta */ }
        var size = new FileInfo(dbPath).Length / 1024.0 / 1024.0;
        return (count, versions, size);

        static string OrNA(string v) => string.IsNullOrWhiteSpace(v) ? "н/д" : v;
    }

    // ──────────────────────────────────────────────
    //  Пакеты IDAPython (Diaphora): проверка при открытии вкладки,
    //  при нехватке - инфобар-ворнинг с готовой pip-командой
    // ──────────────────────────────────────────────

    /// <summary>Единоразовая проверка на всё приложение: idat запускается с пустой
    /// базой и скриптом check_ida_packages.py (до минуты), поэтому при каждом
    /// открытии вкладки не повторяется - см. IdaPackagesCheckState.</summary>
    private void StartIdaPackagesCheck()
    {
        if (IdaPackagesCheckState.Start()) return;

        // Результат может прийти после закрытия вкладки - инфобар трогаем,
        // только если страница ещё подписана.
        IdaPackagesCheckState.Changed += OnIdaPackagesCheckChanged;
        Unloaded += (_, _) => IdaPackagesCheckState.Changed -= OnIdaPackagesCheckChanged;
        ApplyIdaPackagesState();
    }

    private void OnIdaPackagesCheckChanged()
    {
        // Событие приходит из фонового потока - инфобар трогаем в UI-потоке.
        DispatcherQueue.TryEnqueue(ApplyIdaPackagesState);
    }

    private void ApplyIdaPackagesState()
    {
        var result = IdaPackagesCheckState.Result;
        if (result == null)
        {
            IdaPackagesInfoBar.IsOpen = false;
            return;
        }

        if (result.AllInstalled)
        {
            // Всё на месте - блок молчит: ворнинг без причины не нужен.
            IdaPackagesInfoBar.IsOpen = false;
            return;
        }

        if (result.Error != null || result.PythonPath == null)
        {
            // IDA не найдена/не ответила - нейтральное информационное сообщение
            // (не ворнинг: это не отсутствие пакетов, а среда не проверяется).
            IdaPackagesInfoBar.IsOpen = true;
            IdaPackagesInfoBar.Severity = InfoBarSeverity.Informational;
            IdaPackagesInfoBar.Title = "Пакеты IDAPython не проверены";
            IdaPackagesInfoBar.Message = result.Error ?? "Неизвестная ошибка.";
            return;
        }

        var missing = result.Missing.Select(p => p.Name).ToList();
        IdaPackagesInfoBar.IsOpen = true;
        IdaPackagesInfoBar.Severity = InfoBarSeverity.Warning;
        IdaPackagesInfoBar.Title = "Diaphora: не хватает пакетов Python в IDA";
        IdaPackagesInfoBar.Message =
            "В питоне IDA (IDAPython) не установлены пакеты " +
            string.Join(", ", missing) + ". " +
            "Diaphora запустится и выполнит сопоставление функций обычными эвристиками, " +
            "но ML-сопоставление (вкладки «ML matches» и «Best matches» по обученной модели) " +
            "работать не будет.\n" +
            "Установите их вручную командой (интерпретатор IDAPython подставлен):\n" +
            IdaPythonEnvironment.BuildInstallCommand(missing, result.PythonPath);
    }

    /// <summary>Запуск задачи страницы: исключение пишется в AppLog, а не роняет
    /// процесс (см. TaskExtensions.SafeFireAndForget).</summary>
    private void RunSafe(Task task, [CallerMemberName] string? context = null)
        => task.SafeFireAndForget(context ?? "Settings");

    private void RunOnUi(Action a) => UiThread.Run(DispatcherQueue, a);

    private void RunOnUi(Func<Task> a) => UiThread.Run(DispatcherQueue, a, "Settings.RunOnUi");
}