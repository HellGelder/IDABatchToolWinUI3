# Graph Report - IDABatchToolWinUI3  (2026-12-15)

## Corpus Check
- 112 files · ~159,368 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 3, .props 1, .appxmanifest 1)

## Summary
- 2042 nodes · 4070 edges · 116 communities (96 shown, 16 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 117 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `5df00077`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Enrich
- .EnsureEnvironmentAsync
- IdaRunner
- .WarnAsync
- FileItem
- .FindExecutables
- DirectoriesDiffServiceTests
- export_data.py
- AppConfig
- SfaPage
- system_modules.py
- DiffProcessRunner
- Page
- report_bridge.py
- SettingsPage
- JobObject
- VersionCheckService
- .ParseResult
- Page
- DocSearchManager
- ProcessPulse
- Page
- DiffWorker
- HtmlGenWorker
- Window
- .ComputeSimilarity
- McpDocClient
- .ParseProgressLine
- platform_classifier.py
- Page
- .MergeIntoJson
- vipnet_ossl_whitelist.py
- generate_analysis_index
- README.md
- AddAnalysisRunner
- PairRowViewModel
- IdaPackagesCheckState
- generate_analysis_report
- manpages_build.py
- AnalysisStatus
- get_category_description
- DirsDiffStats
- .GitGenerateReportAsync
- AddAnalysisToggle
- DiffTaskRowViewModel
- collect_imports
- IDABatchToolWinUI.csproj
- .ReadJson
- OutcomeTracker
- AnalysisIndexLayoutTest
- _DocCache
- ThemeHelper
- Window
- WhitelistApp
- DiffJson.cs
- _SfaLog
- AnalysisPage
- RoutedEventArgs
- Path
- HtmlGenResult
- MonitorEntry
- ImportScan
- ThreadCardViewModel
- AGENTS.md — контекст проекта для ИИ-агентов (ZCode)
- IDABatchToolWinUI.Tests.csproj
- IDABatchToolWinUI.Services
- .ComparePair
- DiffPage
- LibraryMatchingTest
- PairTreeNodeViewModel
- .ParseLatestVersion
- TaskThreadCard
- AppNotifier.cs
- .ProcessPostPairAsync
- .Run
- .GetIdaExecutable
- VersionConsistencyTests
- VersionCheckState
- DirectoriesDiffService
- TextBox
- IDABatchToolWinUI.Workers
- AppLog
- List
- .Error
- Task
- TextBlock
- App
- RadioButton
- InputScannerTests
- .ExportAsync
- .ExtractArchiveAsync
- .Sync
- EntryKind
- CheckBox
- GitThreadsItems
- BindiffTip
- GitProgress
- GitThreadsGroup
- PairsTree
- StagesPanel
- .ReadManPagesInfo
- MainWindow
- .ApplyToDialog
- .RunOnUi
- .RunAsync
- ProcessRunnerTests
- .Append
- _manpages_get_page
- IDABatchToolWinUI.Diff
- .SafeFireAndForget
- ProcessRegistry
- check_ida_packages.py

## God Nodes (most connected - your core abstractions)
1. `DiffPage` - 79 edges
2. `IDABatchToolWinUI.Services` - 60 edges
3. `Page` - 53 edges
4. `SfaPage` - 42 edges
5. `AnalysisPage` - 41 edges
6. `run_generate()` - 39 edges
7. `DirectoriesDiffService` - 36 edges
8. `DiffWorker` - 36 edges
9. `DiffTaskRowViewModel` - 33 edges
10. `SettingsPage` - 31 edges

## Surprising Connections (you probably didn't know these)
- `App` --inherits--> `Application`  [EXTRACTED]
  App.xaml.cs → App.xaml
- `App` --references--> `IConfigStore`  [EXTRACTED]
  App.xaml.cs → Services/ConfigStore.cs
- `DiffWorker` --references--> `AddAnalysisRunner`  [EXTRACTED]
  Workers/DiffWorker.cs → Diff/AddAnalysisRunner.cs
- `DiffWorker` --references--> `BinDiffService`  [EXTRACTED]
  Workers/DiffWorker.cs → Diff/BinDiffService.cs
- `DiffWorker` --references--> `DiaphoraService`  [EXTRACTED]
  Workers/DiffWorker.cs → Diff/DiaphoraService.cs

## Import Cycles
- None detected.

## Communities (116 total, 16 thin omitted)

### Community 0 - ".Enrich"
Cohesion: 0.20
Nodes (11): Action, Dictionary, HashSet, IEnumerable, List, Tag, DiffJsonEnricher, I1 (+3 more)

### Community 1 - ".EnsureEnvironmentAsync"
Cohesion: 0.15
Nodes (11): Code, LogPath, DispatcherQueue, Func, Task, PythonEnvironmentUi, IReadOnlyList, Task (+3 more)

### Community 2 - "IdaRunner"
Cohesion: 0.13
Nodes (16): Action, CancellationToken, DateTime, Dictionary, IEnumerable, IReadOnlyList, Task, IdaRunner (+8 more)

### Community 3 - ".WarnAsync"
Cohesion: 0.22
Nodes (9): ContentDialogResult, ContentDialog, IReadOnlyList, Task, TextBox, Window, UiDialogs, MainWindow (+1 more)

### Community 4 - "FileItem"
Cohesion: 0.18
Nodes (11): FileItem, ExpectedI64Path, Name, Size, Status, ScanResult, IReadOnlyList, List (+3 more)

### Community 5 - ".FindExecutables"
Cohesion: 0.11
Nodes (13): IReadOnlyDictionary, PlatformDef, IEnumerable, PlatformDef, PlatformInfo, Keys, IEnumerable, List (+5 more)

### Community 6 - "DirectoriesDiffServiceTests"
Cohesion: 0.18
Nodes (8): Diff, Log, Stats, Fact, IReadOnlyList, List, Task, DirectoriesDiffServiceTests

### Community 7 - "export_data.py"
Cohesion: 0.07
Nodes (43): Any, _compute_file_hashes(), _decompile_function(), _elf_flag_names(), _elf_meta_template(), export_to_json(), callback(), _extract_framework_name() (+35 more)

### Community 8 - "AppConfig"
Cohesion: 0.09
Nodes (18): Dictionary, AppConfig, BindiffExecutable, DefaultInputDir, DiffAddAnalysis, IdaExecutable, LogLevel, MaxIda (+10 more)

### Community 9 - "SfaPage"
Cohesion: 0.07
Nodes (16): Action, DispatcherQueueTimer, Func, List, RoutedEventArgs, Tag, Task, SfaPage (+8 more)

### Community 10 - "system_modules.py"
Cohesion: 0.06
Nodes (43): _build_category_key_map(), get_module_category(), get_module_category_and_description(), _manpages_lib_dict(), Логика классификации и группировка модулей по категориям. Linux / Android…, Возвращает категорию и описание категории (используется в отчётах). Поиск по…, Возвращает короткое название категории модуля (или пустую строку). Быстрая…, Строит и кэширует отображение «ключ модуля → категория». Приоритет задаётся… (+35 more)

### Community 11 - "DiffProcessRunner"
Cohesion: 0.15
Nodes (14): Action, CancellationToken, Process, ProcessStartInfo, Regex, Task, TimeSpan, DiffProcessRunner (+6 more)

### Community 12 - "Page"
Cohesion: 0.14
Nodes (21): Content.IsSelected, Content.LeafVisibility, Content.Name, Content.NodeWeight, Content.SizeText, Content.ToolTip, BindiffInfoButton, BrowseLeftButton (+13 more)

### Community 13 - "report_bridge.py"
Cohesion: 0.05
Nodes (72): is_syscall_section(), Системность функции по секции её man-страницы. Системная функция - только из…, _back_link(), _build_internal_set(), build_sfa_index(), _cancel_requested(), _collect_export_jsons(), emit_error() (+64 more)

### Community 14 - "SettingsPage"
Cohesion: 0.14
Nodes (7): Page, Action, Func, IEnumerable, RoutedEventArgs, Task, SettingsPage

### Community 15 - "JobObject"
Cohesion: 0.10
Nodes (17): IDisposable, IO_COUNTERS, JOBOBJECT_BASIC_LIMIT_INFORMATION, JOBOBJECT_EXTENDED_LIMIT_INFORMATION, IReadOnlyList, ArtifactCleanup, DllImport, IntPtr (+9 more)

### Community 16 - "VersionCheckService"
Cohesion: 0.20
Nodes (8): AssemblyInformationalVersionAttribute, CancellationToken, Regex, Task, TimeSpan, VersionCheckService, CurrentVersion, Version

### Community 17 - ".ParseResult"
Cohesion: 0.12
Nodes (13): CancellationToken, IReadOnlyList, Task, TimeSpan, IdaPackageInfo, Installed, IdaPythonCheckResult, AllInstalled (+5 more)

### Community 18 - "Page"
Cohesion: 0.08
Nodes (32): BrowseDirButton, CancelButton, CleanupCheck, DeleteJsonCheck, DetailsButton, ErrorLogTextBox, GenerateHtmlButton, InputDirTextBox (+24 more)

### Community 19 - "DocSearchManager"
Cohesion: 0.09
Nodes (18): _decode_bytes(), DocSearchManager, _get_mcp_client(), _kill_process_tree(), _normalize_func_name(), _parse_npx_results(), Общий клиент MCP. Создаётся один раз: пул поиска состоит из нескольких потоков,…, Менеджер параллельного поиска документации MS Learn. - Пул потоков (по… (+10 more)

### Community 20 - "ProcessPulse"
Cohesion: 0.13
Nodes (15): Bytes, IoCounters, Mtime, CancellationToken, CancellationTokenSource, DateTime, DllImport, IntPtr (+7 more)

### Community 21 - "Page"
Cohesion: 0.10
Nodes (25): Page, SfaBrowseDirButton, SfaCancelButton, SfaCleanupCheck, SfaDeleteJsonCheck, SfaErrorLogTextBox, SfaGenerateHtmlButton, SfaInputDirTextBox (+17 more)

### Community 22 - "DiffWorker"
Cohesion: 0.11
Nodes (18): IdenticalPairsService, CancellationToken, CancellationTokenSource, IReadOnlyList, Task, DiffWorker, AddOutputDir, BindiffPath (+10 more)

### Community 23 - "HtmlGenWorker"
Cohesion: 0.14
Nodes (12): Msg, Stopwatch, StreamWriter, Cur, IReadOnlyList, Process, Task, HtmlGenWorker (+4 more)

### Community 24 - "Window"
Cohesion: 0.24
Nodes (9): RowsList, SessionText, SummaryText, ThreadCards, ThreadsPanel, Window, ItemsControl, StackPanel (+1 more)

### Community 25 - ".ComputeSimilarity"
Cohesion: 0.24
Nodes (6): Reason, HexdumpDiffService, Similarity, Skipped, Fact, HexdumpDiffServiceTests

### Community 26 - "McpDocClient"
Cohesion: 0.11
Nodes (17): _mcp_load_cached_session(), _mcp_save_cached_session(), _mcp_session_cache_path(), _McpConnection, McpDocClient, Клиент Microsoft Learn MCP: постоянное соединение, запрос на функцию. Замена…, POST к MCP по keep-alive соединению текущего потока. TLS-рукопожатие на каждый…, (session_id, tool) из кэша learn-cli - один раз на клиент. (+9 more)

### Community 27 - ".ParseProgressLine"
Cohesion: 0.18
Nodes (9): Best, Total, Done, Partial, Percent, Remaining, Fact, DiffProcessRunnerTests (+1 more)

### Community 28 - "platform_classifier.py"
Cohesion: 0.10
Nodes (14): Словари для Android-модулей. Правила поддержки словарей: 1. Каждый модуль…, Классификатор импортированных модулей с детальными описаниями., linux_soname_descriptions(), soname и короткая форма → описание библиотеки (анализ ПО). Ключи - glibc- и…, BasePlatformClassifier, classify_module(), CompositeClassifier, LinuxClassifier (+6 more)

### Community 29 - "Page"
Cohesion: 0.09
Nodes (33): AutoBindiffButton, AutoIdaButton, BindiffPathTextBox, BrowseBindiffButton, BrowseIdaButton, CheckManPagesButton, CheckUtilsButton, CopyIdaPackagesCommandButton (+25 more)

### Community 30 - ".MergeIntoJson"
Cohesion: 0.14
Nodes (16): Address, Dictionary, IEnumerable, List, SqliteConnection, DiaphoraMatch, DiaphoraParser, DiaphoraParseResult (+8 more)

### Community 31 - "vipnet_ossl_whitelist.py"
Cohesion: 0.17
Nodes (18): _details(), _esc(), main(), _module_table(), _parse_whitelist(), _pe_exports(), ViPNet OSSL — белый перечень по таблицам импорта. Утилита пакета IDA Batch…, Формирует HTML-отчёт. (+10 more)

### Community 32 - "generate_analysis_index"
Cohesion: 0.08
Nodes (39): category_name_ru(), module_library_key(), Таксономия man-pages - единственная таблица соответствия для классификации…, Русское название категории man-pages для интерфейса. Категории man-pages…, Базовая секция man: «2const»/«2type» → «2», «3type» → «3»., Русское название категории-секции man ('' - секция неизвестна)., Порядок тега секции у модуля (системные → библиотечные → прочие)., Названия категорий-секций в порядке левой панели индекса. (+31 more)

### Community 33 - "README.md"
Cohesion: 0.08
Nodes (25): Git-сравнение (исходники), HTML‑отчёты, IDA Batch Tool - WinUI 3 (исполнение 2), Python‑часть (мосты и скрипты), Release‑публикация и переносимая поставка, Анализ СФ (системных функций), Архитектура, Быстрый старт (из исходников) (+17 more)

### Community 34 - "AddAnalysisRunner"
Cohesion: 0.32
Nodes (8): Action, CancellationToken, List, Task, AddAnalysisRunner, StageFile, DiffPair, Stem

### Community 35 - "PairRowViewModel"
Cohesion: 0.14
Nodes (14): DirScanResult, IList, INotifyPropertyChanged, PairRowViewModel, IsSelected, Pair, RelKey, SizeText (+6 more)

### Community 36 - "IdaPackagesCheckState"
Cohesion: 0.24
Nodes (3): IdaPackagesCheckState, IsRunning, Result

### Community 37 - "generate_analysis_report"
Cohesion: 0.08
Nodes (27): describe_section(), describe_segment(), _normalize(), Справочник назначений секций и сегментов ELF на русском языке. Используется в…, Приводит имя секции/сегмента к виду, пригодному для поиска в словаре., Возвращает словесное назначение секции ELF. Порядок поиска: точное имя →…, Возвращает словесное назначение сегмента (программного заголовка) ELF. Args:…, _api_to_release() (+19 more)

### Community 38 - "manpages_build.py"
Cohesion: 0.17
Nodes (15): _collect_pages(), _library_tokens(), main(), render_one(), _names_and_summary(), Сборка встроенной БД man-pages для исполнения 2 (IDABatchToolWinUI). Собирает…, Короткие имена библиотек из секции LIBRARY/БИБЛИОТЕКА. Токены в скобках…, Рендер roff → HTML через pandoc (ман-ридер, stdin/stdout). (+7 more)

### Community 39 - "AnalysisStatus"
Cohesion: 0.10
Nodes (17): Canvas, Color, IEnumerable, List, TreemapControl, TreemapSegment, Grid, Rectangle (+9 more)

### Community 40 - "get_category_description"
Cohesion: 0.50
Nodes (4): get_category_description(), Словесное описание категории (пусто для неизвестной категории)., _category_description(), Описание категории из словарей классификатора (пусто для эвристических…

### Community 41 - "DirsDiffStats"
Cohesion: 0.47
Nodes (4): DirsDiffStats, HasErrors, ModuleOutcome, ModuleRunResult

### Community 42 - ".GitGenerateReportAsync"
Cohesion: 0.31
Nodes (4): IReadOnlyList, GitDiffReportService, ModuleManifestEntry, HasDiff

### Community 43 - "AddAnalysisToggle"
Cohesion: 0.33
Nodes (4): AddAnalysisToggle, DiffProgressRing, ProgressRing, ToggleSwitch

### Community 44 - "DiffTaskRowViewModel"
Cohesion: 0.08
Nodes (19): DateTime, TimeSpan, DiffTaskRowViewModel, BindiffDisplay, BindiffRaw, Cpu, DiaphoraDisplay, DiaphoraRaw (+11 more)

### Community 45 - "collect_imports"
Cohesion: 0.12
Nodes (16): _base_stem(), collect_imports(), is_export_source(), _iter_units(), normalize_symbol(), Приводит импортируемое имя к виду словарей. Снимает ``__imp_`` (MSVC), версию…, Имя базы без служебных суффиксов: ``.i64``, ``.idb``, ``.export.json``., True для самой библиотеки OSSL (libcrypto* / libssl*). Такие базы — источники… (+8 more)

### Community 46 - "IDABatchToolWinUI.csproj"
Cohesion: 0.25
Nodes (7): net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk, CommunityToolkit.WinUI.Controls.Sizers (8.2.251219), Microsoft.Windows.SDK.BuildTools (10.0.28000.2705), Microsoft.Windows.SDK.BuildTools.WinApp (0.6.1), Microsoft.WindowsAppSDK (2.4.0)

### Community 47 - ".ReadJson"
Cohesion: 0.20
Nodes (9): Dictionary, Dictionary, DiffJson, JsonElement, Dictionary, Fact, List, SqliteConnection (+1 more)

### Community 48 - "OutcomeTracker"
Cohesion: 0.26
Nodes (7): ConcurrentDictionary, OutcomeTracker, Failed, Succeeded, Total, Fact, OutcomeTrackerTests

### Community 49 - "AnalysisIndexLayoutTest"
Cohesion: 0.16
Nodes (4): AnalysisIndexLayoutTest, ModuleStatusTagsTest, Тесты компоновки сводного индекса анализа ПО (решения владельца 2026-11-10).…, Правило колонки «Тег»: системность и принадлежность папке.

### Community 51 - "ThemeHelper"
Cohesion: 0.23
Nodes (7): ElementTheme, List, Window, ThemeHelper, CurrentElementTheme, CurrentTheme, WeakReference

### Community 52 - "Window"
Cohesion: 0.16
Nodes (14): AppTitleBar, NavAnalysis, NavDiff, NavFrame, NavSettings, NavSettingsBadge, NavSfa, NavView (+6 more)

### Community 53 - "WhitelistApp"
Cohesion: 0.24
Nodes (4): find_idat(), Ищет idat64.exe/idat.exe: параметр, config.yaml, env, Program Files, PATH., Окно настройки и запуска анализа импортов., WhitelistApp

### Community 55 - "_SfaLog"
Cohesion: 0.33
Nodes (4): _manpages_open(), Открывает БД man-pages: первый читаемый файл из списка кандидатов. Базы старой…, Журнал генерации СФ (sfa_debug.log рядом с отчётами) - аналог _log…, _SfaLog

### Community 56 - "AnalysisPage"
Cohesion: 0.21
Nodes (5): DispatcherQueueTimer, List, Task, AnalysisPage, IsBusy

### Community 58 - "Path"
Cohesion: 0.13
Nodes (13): Path, LinuxReportsTest, Системность функций и теги модулей на синтетическом экспорте., Синтетический ELF-экспорт: системные, библиотечные и сырые вызовы., _write_export(), main(), _open_tar(), Распаковка man-страниц из архива корпуса в плоский каталог man*/. Поддержка:… (+5 more)

### Community 61 - "HtmlGenResult"
Cohesion: 0.13
Nodes (15): HtmlGenResult, CachedTotal, FoundCount, GeneratedCount, IndexPath, InputDir, Platform, ReportsDir (+7 more)

### Community 62 - "MonitorEntry"
Cohesion: 0.05
Nodes (45): DateTime, IEnumerable, IReadOnlyList, List, AnalysisMonitor, IsSessionActive, MaxWorkers, MonitorEntry (+37 more)

### Community 63 - "ImportScan"
Cohesion: 0.24
Nodes (4): ImportedSymbol, ImportScan, Функция, импортируемая хотя бы одной базой., (модуль, импортов, белых, вне перечня, прочих) по убыванию импортов.

### Community 64 - "ThreadCardViewModel"
Cohesion: 0.15
Nodes (7): ThreadCardViewModel, ModuleText, ProgressText, Side1Text, Side2Text, StateText, Title

### Community 65 - "AGENTS.md — контекст проекта для ИИ-агентов (ZCode)"
Cohesion: 0.29
Nodes (6): AGENTS.md — контекст проекта для ИИ-агентов (ZCode), Грабли (проверено на этом коде), Зоны MOTW / SmartScreen (правило сборки поставки), О проекте, Сборка и запуск, Стандарты

### Community 66 - "IDABatchToolWinUI.Tests.csproj"
Cohesion: 0.40
Nodes (4): xunit.v3 (4.0.2), net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk

### Community 67 - "IDABatchToolWinUI.Services"
Cohesion: 0.18
Nodes (3): IDABatchToolWinUI.Services, IDABatchToolWinUI, IDABatchToolWinUI.Tests

### Community 68 - ".ComparePair"
Cohesion: 0.17
Nodes (7): chunk, EntryKind, FileStream, hash, isBinary, kind, lines

### Community 69 - "DiffPage"
Cohesion: 0.10
Nodes (7): Cur, DispatcherQueueTimer, ObservableCollection, Queue, DiffPage, IsBusy, TextBlock

### Community 71 - "PairTreeNodeViewModel"
Cohesion: 0.17
Nodes (11): FontWeight, Visibility, PairTreeNodeViewModel, IsFolder, IsSelected, LeafVisibility, Name, NodeWeight (+3 more)

### Community 72 - ".ParseLatestVersion"
Cohesion: 0.27
Nodes (4): Fact, InlineData, Theory, VersionCheckServiceTests

### Community 75 - "TaskThreadCard"
Cohesion: 0.22
Nodes (9): Brush, Visibility, TaskThreadCard, BusyVisibility, CardBorder, FileName, FreeVisibility, IsBusy (+1 more)

### Community 77 - ".ProcessPostPairAsync"
Cohesion: 0.14
Nodes (13): Action, CancellationToken, Task, BinDiffService, Action, CancellationToken, Task, DiffPairProcessor (+5 more)

### Community 78 - ".Run"
Cohesion: 0.22
Nodes (7): excluded, newFiles, oldFiles, Action, CancellationToken, Dictionary, IReadOnlyList

### Community 81 - "VersionCheckState"
Cohesion: 0.21
Nodes (5): VersionCheckResult, VersionCheckState, NoticeRead, Result, WindowActivatedEventArgs

### Community 82 - "DirectoriesDiffService"
Cohesion: 0.12
Nodes (10): EnumerationOptions, ConcurrentDictionary, IEnumerable, Queue, Regex, Task, DirectoriesDiffService, ModuleInfo (+2 more)

### Community 83 - "TextBox"
Cohesion: 0.20
Nodes (10): DiffErrorTextBox, GitExcludesTextBox, GitLogTextBox, GitNewDirTextBox, GitOldDirTextBox, GitOutDirTextBox, LeftDirTextBox, OutputDirTextBox (+2 more)

### Community 85 - "AppLog"
Cohesion: 0.20
Nodes (6): Exception, IEnumerable, IReadOnlyList, List, AppLog, LogDirectories

### Community 86 - "List"
Cohesion: 0.58
Nodes (4): A, B, Kind, List

### Community 88 - "Task"
Cohesion: 0.16
Nodes (7): Action, CancellationToken, CancellationTokenSource, Func, IReadOnlyList, RoutedEventArgs, Task

### Community 89 - "TextBlock"
Cohesion: 0.29
Nodes (7): BindiffTipText, CurrentFileLabel, GitModulesProgress, GitStatusText, MapStatusLabel, TaskSummaryText, TextBlock

### Community 90 - "App"
Cohesion: 0.25
Nodes (5): Application, Window, App, ConfigStore, LaunchActivatedEventArgs

### Community 91 - "RadioButton"
Cohesion: 0.50
Nodes (4): EngineBindiff, EngineBoth, EngineDiaphora, RadioButton

### Community 92 - "InputScannerTests"
Cohesion: 0.48
Nodes (3): Fact, Task, InputScannerTests

### Community 93 - ".ExportAsync"
Cohesion: 0.17
Nodes (10): Action, CancellationToken, Reason, Task, DiaphoraService, CancellationToken, Func, List (+2 more)

### Community 95 - ".Sync"
Cohesion: 0.20
Nodes (7): IReadOnlyList, ObservableCollection, ObservableListSync, Action, Fact, ObservableCollection, ObservableListSyncTests

### Community 96 - "EntryKind"
Cohesion: 0.33
Nodes (6): EntryKind, Added, BinaryDiffer, Candidate, Deleted, Same

### Community 97 - "CheckBox"
Cohesion: 0.40
Nodes (5): GitFullDiffCheckBox, GitModulesCheckBox, GitSourcesOnlyCheckBox, HeaderCheckBox, CheckBox

### Community 98 - "GitThreadsItems"
Cohesion: 0.67
Nodes (3): GitThreadsItems, TaskRowsList, ItemsControl

### Community 104 - ".ReadManPagesInfo"
Cohesion: 0.50
Nodes (3): Count, SizeMb, Versions

### Community 105 - "MainWindow"
Cohesion: 0.18
Nodes (9): AnalysisPage, DiffPage, Dictionary, Task, MainWindow, NavigationView, NavigationViewSelectionChangedEventArgs, SfaPage (+1 more)

### Community 108 - ".RunOnUi"
Cohesion: 0.20
Nodes (7): Action, Func, Action, DispatcherQueue, Func, Task, UiThread

### Community 109 - ".RunAsync"
Cohesion: 0.19
Nodes (9): Action, CancellationToken, Process, ProcessStartInfo, Task, TimeSpan, ProcessResult, Success (+1 more)

### Community 110 - "ProcessRunnerTests"
Cohesion: 0.49
Nodes (4): Fact, ProcessStartInfo, Task, ProcessRunnerTests

### Community 111 - ".Append"
Cohesion: 0.38
Nodes (4): DependencyObject, ScrollViewer, TextBox, UiLog

### Community 112 - "_manpages_get_page"
Cohesion: 0.25
Nodes (8): lang_rank(), Порядок секции man для выбора страницы (неизвестные - в конец)., Порядок языка: русская страница предпочитается английской., section_rank(), _manpages_candidates(), _manpages_get_page(), Варианты имени для поиска man-pages: без версии символа (@GLIBC_...) и без…, Документация функции из встроенной БД man-pages. Одна страница на функцию по…

### Community 114 - "IDABatchToolWinUI.Diff"
Cohesion: 0.12
Nodes (7): IDABatchToolWinUI.Controls, IDABatchToolWinUI.Models, IDABatchToolWinUI.Diff, BinDiffParser, Action, DiffPassRunner, Outcomes

### Community 115 - ".SafeFireAndForget"
Cohesion: 0.33
Nodes (4): Action, Exception, Task, TaskExtensions

### Community 116 - "ProcessRegistry"
Cohesion: 0.18
Nodes (7): AppWindow, AppWindowClosingEventArgs, ConcurrentDictionary, Task, TimeSpan, ProcessRegistry, HasActive

### Community 118 - "check_ida_packages.py"
Cohesion: 0.43
Nodes (7): _args(), _argv_param(), check_packages(), main(), _module_version(), _python_home_and_exe(), Скрипт проверки пакетов Python, нужных ML-эвристикам Diaphora…

## Knowledge Gaps
- **239 isolated node(s):** `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile`, `MatchedFunctions`, `Unmatched1` (+234 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 693 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **16 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `FileItem` connect `FileItem` to `AnalysisPage`, `SfaPage`, `Path`, `AnalysisStatus`?**
  _High betweenness centrality (0.327) - this node is a cross-community bridge._
- **Why does `Path` connect `Path` to `FileItem`, `manpages_build.py`, `collect_imports`, `WhitelistApp`, `vipnet_ossl_whitelist.py`?**
  _High betweenness centrality (0.325) - this node is a cross-community bridge._
- **Why does `IDABatchToolWinUI.Services` connect `IDABatchToolWinUI.Services` to `.EnsureEnvironmentAsync`, `IdaRunner`, `FileItem`, `.FindExecutables`, `AppConfig`, `JobObject`, `.ParseResult`, `ProcessPulse`, `IdaPackagesCheckState`, `AnalysisStatus`, `DirsDiffStats`, `.GitGenerateReportAsync`, `OutcomeTracker`, `ThemeHelper`, `MonitorEntry`, `.ParseLatestVersion`, `AppNotifier.cs`, `.GetIdaExecutable`, `VersionCheckState`, `IDABatchToolWinUI.Workers`, `AppLog`, `.Error`, `App`, `.ExtractArchiveAsync`, `.Sync`, `.RunOnUi`, `.RunAsync`, `.Append`, `IDABatchToolWinUI.Diff`, `.SafeFireAndForget`, `ProcessRegistry`?**
  _High betweenness centrality (0.207) - this node is a cross-community bridge._
- **What connects `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile` to the rest of the system?**
  _239 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `IdaRunner` be split into smaller, more focused modules?**
  _Cohesion score 0.13105413105413105 - nodes in this community are weakly interconnected._
- **Should `.FindExecutables` be split into smaller, more focused modules?**
  _Cohesion score 0.11229946524064172 - nodes in this community are weakly interconnected._
- **Should `export_data.py` be split into smaller, more focused modules?**
  _Cohesion score 0.0730804810360777 - nodes in this community are weakly interconnected._