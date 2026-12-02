# Graph Report - IDABatchToolWinUI3  (2026-12-02)

## Corpus Check
- 106 files · ~151,835 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 3, .props 1, .appxmanifest 1)

## Summary
- 1931 nodes · 3842 edges · 101 communities (84 shown, 11 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 117 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `9290848c`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Enrich
- HtmlGenWorker
- IdaRunner
- .WarnAsync
- MonitorEntry
- .FindExecutables
- DirectoriesDiffService
- export_data.py
- AppConfig
- SettingsPage
- system_modules.py
- ArtifactValidatorTests
- Page
- report_bridge.py
- SfaPage
- JobObject
- VersionCheckService
- AnalysisPage
- Page
- DocSearchManager
- ProcessPulse
- Page
- DiffWorker
- OutcomeTracker
- Window
- .ComputeSimilarity
- McpDocClient
- DiffProcessRunner
- platform_classifier.py
- Page
- .MergeIntoJson
- vipnet_ossl_whitelist.py
- manpages_taxonomy.py
- README.md
- .ReadJson
- PairRowViewModel
- .GitStartAsync
- generate_analysis_report
- manpages_build.py
- AnalysisStatus
- IDABatchToolWinUI.Diff
- .StartComparisonAsync
- .GitGenerateReportAsync
- FileItem
- DiffTaskRowViewModel
- collect_imports
- IDABatchToolWinUI.csproj
- .WriteJson
- App
- AnalysisIndexLayoutTest
- _DocCache
- ThemeHelper
- MainWindow
- WhitelistApp
- .Parse
- _SfaLog
- PairTreeNodeViewModel
- AnalysisWorker
- Path
- IDABatchToolWinUI.Models
- ConfigService
- ImportScan
- ThreadCardViewModel
- AGENTS.md — контекст проекта для ИИ-агентов (ZCode)
- IDABatchToolWinUI.Tests.csproj
- IDABatchToolWinUI.Services
- .ExportAsync
- DiffPage
- LibraryMatchingTest
- .RunOnUi
- generate_analysis_index
- TaskThreadCard
- AppNotifier.cs
- .ProcessPostPairAsync
- HtmlGenResult
- .ParseProgressLine
- RoutedEventArgs
- .StartDocsSearchAsync
- VersionCheckState
- .Save
- .RunAsync
- AppLog
- ToolLocator
- ProcessRunnerTests
- VersionConsistencyTests
- .RunScriptOnBaseAsync
- .Error
- .ParseLatestVersion
- InputScannerTests
- Task
- .ExtractArchiveAsync
- ProcessResult
- .SafeFireAndForget
- .ShadowRect_Loaded
- .ReadManPagesInfo

## God Nodes (most connected - your core abstractions)
1. `DiffPage` - 77 edges
2. `IDABatchToolWinUI.Services` - 55 edges
3. `Page` - 47 edges
4. `SfaPage` - 42 edges
5. `AnalysisPage` - 41 edges
6. `run_generate()` - 39 edges
7. `DiffWorker` - 36 edges
8. `DirectoriesDiffService` - 35 edges
9. `DiffTaskRowViewModel` - 33 edges
10. `HtmlGenWorker` - 28 edges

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

## Communities (101 total, 11 thin omitted)

### Community 0 - ".Enrich"
Cohesion: 0.20
Nodes (11): Action, Dictionary, HashSet, IEnumerable, List, Tag, DiffJsonEnricher, I1 (+3 more)

### Community 1 - "HtmlGenWorker"
Cohesion: 0.14
Nodes (12): Msg, Stopwatch, StreamWriter, Cur, IReadOnlyList, Process, Task, HtmlGenWorker (+4 more)

### Community 2 - "IdaRunner"
Cohesion: 0.12
Nodes (12): Action, DateTime, IEnumerable, IdaRunner, ErrorCallback, FileDoneCallback, FileStartCallback, IdatPath (+4 more)

### Community 3 - ".WarnAsync"
Cohesion: 0.19
Nodes (10): ContentDialogResult, ContentDialog, ContentDialog, IReadOnlyList, Task, TextBox, Window, UiDialogs (+2 more)

### Community 4 - "MonitorEntry"
Cohesion: 0.05
Nodes (43): DateTime, IEnumerable, IReadOnlyList, List, AnalysisMonitor, IsSessionActive, MaxWorkers, MonitorEntry (+35 more)

### Community 5 - ".FindExecutables"
Cohesion: 0.13
Nodes (12): IReadOnlyDictionary, PlatformDef, IEnumerable, PlatformDef, PlatformInfo, Keys, List, ExecutableFinder (+4 more)

### Community 6 - "DirectoriesDiffService"
Cohesion: 0.05
Nodes (42): A, B, chunk, Kind, Diff, EntryKind, excluded, files (+34 more)

### Community 7 - "export_data.py"
Cohesion: 0.07
Nodes (43): Any, _compute_file_hashes(), _decompile_function(), _elf_flag_names(), _elf_meta_template(), export_to_json(), callback(), _extract_framework_name() (+35 more)

### Community 8 - "AppConfig"
Cohesion: 0.14
Nodes (12): AppConfig, BindiffExecutable, DefaultInputDir, DiffAddAnalysis, IdaExecutable, LogLevel, MaxIda, Theme (+4 more)

### Community 9 - "SettingsPage"
Cohesion: 0.18
Nodes (6): Action, Func, IEnumerable, RoutedEventArgs, Task, SettingsPage

### Community 10 - "system_modules.py"
Cohesion: 0.05
Nodes (45): _build_category_key_map(), get_module_category(), get_module_category_and_description(), _manpages_lib_dict(), Логика классификации и группировка модулей по категориям. Linux / Android…, Возвращает категорию и описание категории (используется в отчётах). Поиск по…, Возвращает короткое название категории модуля (или пустую строку). Быстрая…, Строит и кэширует отображение «ключ модуля → категория». Приоритет задаётся… (+37 more)

### Community 11 - "ArtifactValidatorTests"
Cohesion: 0.20
Nodes (3): ArtifactValidator, Fact, ArtifactValidatorTests

### Community 12 - "Page"
Cohesion: 0.05
Nodes (58): AddAnalysisToggle, BindiffInfoButton, BindiffTip, BindiffTipText, BrowseLeftButton, BrowseOutputButton, BrowseRightButton, CancelDiffButton (+50 more)

### Community 13 - "report_bridge.py"
Cohesion: 0.06
Nodes (64): _back_link(), _build_internal_set(), build_sfa_index(), _cancel_requested(), _collect_export_jsons(), emit_error(), emit_progress(), emit_result() (+56 more)

### Community 14 - "SfaPage"
Cohesion: 0.17
Nodes (5): DispatcherQueueTimer, List, RoutedEventArgs, SfaPage, IsBusy

### Community 15 - "JobObject"
Cohesion: 0.10
Nodes (17): IDisposable, IO_COUNTERS, JOBOBJECT_BASIC_LIMIT_INFORMATION, JOBOBJECT_EXTENDED_LIMIT_INFORMATION, IReadOnlyList, ArtifactCleanup, DllImport, IntPtr (+9 more)

### Community 16 - "VersionCheckService"
Cohesion: 0.18
Nodes (8): AssemblyInformationalVersionAttribute, Regex, TimeSpan, VersionCheckService, CurrentVersion, InlineData, Theory, Version

### Community 17 - "AnalysisPage"
Cohesion: 0.19
Nodes (6): Page, DispatcherQueueTimer, List, Task, AnalysisPage, IsBusy

### Community 18 - "Page"
Cohesion: 0.09
Nodes (28): BrowseDirButton, CancelButton, CleanupCheck, DeleteJsonCheck, ErrorLogTextBox, GenerateHtmlButton, InputDirTextBox, MaxIdaSlider (+20 more)

### Community 19 - "DocSearchManager"
Cohesion: 0.08
Nodes (20): _decode_bytes(), DocSearchManager, _find_npx(), _get_mcp_client(), _kill_process_tree(), _normalize_func_name(), _parse_npx_results(), Общий клиент MCP. Создаётся один раз: пул поиска состоит из нескольких потоков,… (+12 more)

### Community 20 - "ProcessPulse"
Cohesion: 0.13
Nodes (15): Bytes, IoCounters, Mtime, CancellationToken, CancellationTokenSource, DateTime, DllImport, IntPtr (+7 more)

### Community 21 - "Page"
Cohesion: 0.10
Nodes (25): Page, SfaBrowseDirButton, SfaCancelButton, SfaCleanupCheck, SfaDeleteJsonCheck, SfaErrorLogTextBox, SfaGenerateHtmlButton, SfaInputDirTextBox (+17 more)

### Community 22 - "DiffWorker"
Cohesion: 0.10
Nodes (18): IdenticalPairsService, CancellationToken, CancellationTokenSource, IReadOnlyList, Task, DiffWorker, AddOutputDir, BindiffPath (+10 more)

### Community 23 - "OutcomeTracker"
Cohesion: 0.26
Nodes (7): ConcurrentDictionary, OutcomeTracker, Failed, Succeeded, Total, Fact, OutcomeTrackerTests

### Community 24 - "Window"
Cohesion: 0.24
Nodes (9): RowsList, SessionText, SummaryText, ThreadCards, ThreadsPanel, Window, ItemsControl, StackPanel (+1 more)

### Community 25 - ".ComputeSimilarity"
Cohesion: 0.24
Nodes (6): Reason, HexdumpDiffService, Similarity, Skipped, Fact, HexdumpDiffServiceTests

### Community 26 - "McpDocClient"
Cohesion: 0.11
Nodes (17): _mcp_load_cached_session(), _mcp_save_cached_session(), _mcp_session_cache_path(), _McpConnection, McpDocClient, Клиент Microsoft Learn MCP: постоянное соединение, запрос на функцию. Замена…, POST к MCP по keep-alive соединению текущего потока. TLS-рукопожатие на каждый…, (session_id, tool) из кэша learn-cli - один раз на клиент. (+9 more)

### Community 27 - "DiffProcessRunner"
Cohesion: 0.11
Nodes (19): Action, CancellationToken, Process, ProcessStartInfo, Regex, Task, TimeSpan, DiffProcessRunner (+11 more)

### Community 28 - "platform_classifier.py"
Cohesion: 0.10
Nodes (14): Словари для Android-модулей. Правила поддержки словарей: 1. Каждый модуль…, Классификатор импортированных модулей с детальными описаниями., linux_soname_descriptions(), soname и короткая форма → описание библиотеки (анализ ПО). Ключи - glibc- и…, BasePlatformClassifier, classify_module(), CompositeClassifier, LinuxClassifier (+6 more)

### Community 29 - "Page"
Cohesion: 0.13
Nodes (23): AutoBindiffButton, AutoIdaButton, BindiffPathTextBox, BrowseBindiffButton, BrowseIdaButton, CheckManPagesButton, CheckUtilsButton, IdatPathTextBox (+15 more)

### Community 30 - ".MergeIntoJson"
Cohesion: 0.20
Nodes (12): Address, Dictionary, IEnumerable, List, DiaphoraMatch, DiaphoraParser, DiaphoraParseResult, AlgorithmDistribution (+4 more)

### Community 31 - "vipnet_ossl_whitelist.py"
Cohesion: 0.17
Nodes (18): _details(), _esc(), main(), _module_table(), _parse_whitelist(), _pe_exports(), ViPNet OSSL — белый перечень по таблицам импорта. Утилита пакета IDA Batch…, Формирует HTML-отчёт. (+10 more)

### Community 32 - "manpages_taxonomy.py"
Cohesion: 0.09
Nodes (29): category_name_ru(), is_syscall_section(), lang_rank(), Таксономия man-pages - единственная таблица соответствия для классификации…, Русское название категории man-pages для интерфейса. Категории man-pages…, Порядок секции man для выбора страницы (неизвестные - в конец)., Порядок языка: русская страница предпочитается английской., Базовая секция man: «2const»/«2type» → «2», «3type» → «3». (+21 more)

### Community 33 - "README.md"
Cohesion: 0.08
Nodes (25): Git-сравнение (исходники), HTML‑отчёты, IDA Batch Tool - WinUI 3 (исполнение 2), Python‑часть (мосты и скрипты), Release‑публикация и переносимая поставка, Анализ СФ (системных функций), Архитектура, Быстрый старт (из исходников) (+17 more)

### Community 34 - ".ReadJson"
Cohesion: 0.30
Nodes (8): Action, CancellationToken, List, Task, AddAnalysisRunner, StageFile, DiffPair, Stem

### Community 35 - "PairRowViewModel"
Cohesion: 0.14
Nodes (13): DirScanResult, IList, PairRowViewModel, IsSelected, Pair, RelKey, SizeText, ToolTip (+5 more)

### Community 36 - ".GitStartAsync"
Cohesion: 0.13
Nodes (7): DependencyObject, CancellationToken, CancellationTokenSource, IReadOnlyList, ScrollViewer, TextBox, UiLog

### Community 37 - "generate_analysis_report"
Cohesion: 0.08
Nodes (27): describe_section(), describe_segment(), _normalize(), Справочник назначений секций и сегментов ELF на русском языке. Используется в…, Приводит имя секции/сегмента к виду, пригодному для поиска в словаре., Возвращает словесное назначение секции ELF. Порядок поиска: точное имя →…, Возвращает словесное назначение сегмента (программного заголовка) ELF. Args:…, _api_to_release() (+19 more)

### Community 38 - "manpages_build.py"
Cohesion: 0.17
Nodes (15): _collect_pages(), _library_tokens(), main(), render_one(), _names_and_summary(), Сборка встроенной БД man-pages для исполнения 2 (IDABatchToolWinUI). Собирает…, Короткие имена библиотек из секции LIBRARY/БИБЛИОТЕКА. Токены в скобках…, Рендер roff → HTML через pandoc (ман-ридер, stdin/stdout). (+7 more)

### Community 39 - "AnalysisStatus"
Cohesion: 0.06
Nodes (28): Canvas, Code, Color, IEnumerable, List, TreemapControl, TreemapSegment, Grid (+20 more)

### Community 40 - "IDABatchToolWinUI.Diff"
Cohesion: 0.17
Nodes (5): IDABatchToolWinUI.Diff, BinDiffParser, Action, DiffPassRunner, Outcomes

### Community 41 - ".StartComparisonAsync"
Cohesion: 0.22
Nodes (4): Action, Func, RoutedEventArgs, Task

### Community 42 - ".GitGenerateReportAsync"
Cohesion: 0.25
Nodes (4): IReadOnlyList, GitDiffReportService, ModuleManifestEntry, HasDiff

### Community 43 - "FileItem"
Cohesion: 0.20
Nodes (11): FileItem, ExpectedI64Path, Name, Size, Status, ScanResult, IReadOnlyList, List (+3 more)

### Community 44 - "DiffTaskRowViewModel"
Cohesion: 0.08
Nodes (19): DateTime, TimeSpan, DiffTaskRowViewModel, BindiffDisplay, BindiffRaw, Cpu, DiaphoraDisplay, DiaphoraRaw (+11 more)

### Community 45 - "collect_imports"
Cohesion: 0.12
Nodes (16): _base_stem(), collect_imports(), is_export_source(), _iter_units(), normalize_symbol(), Приводит импортируемое имя к виду словарей. Снимает ``__imp_`` (MSVC), версию…, Имя базы без служебных суффиксов: ``.i64``, ``.idb``, ``.export.json``., True для самой библиотеки OSSL (libcrypto* / libssl*). Такие базы — источники… (+8 more)

### Community 46 - "IDABatchToolWinUI.csproj"
Cohesion: 0.25
Nodes (7): net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk, CommunityToolkit.WinUI.Controls.Sizers (8.2.251219), Microsoft.Windows.SDK.BuildTools (10.0.28000.2705), Microsoft.Windows.SDK.BuildTools.WinApp (0.6.1), Microsoft.WindowsAppSDK (2.4.0)

### Community 47 - ".WriteJson"
Cohesion: 0.33
Nodes (5): Dictionary, Fact, List, SqliteConnection, DiffParserTests

### Community 48 - "App"
Cohesion: 0.20
Nodes (5): Application, Window, App, ConfigStore, IDABatchToolWinUI

### Community 49 - "AnalysisIndexLayoutTest"
Cohesion: 0.16
Nodes (4): AnalysisIndexLayoutTest, ModuleStatusTagsTest, Тесты компоновки сводного индекса анализа ПО (решения владельца 2026-11-10).…, Правило колонки «Тег»: системность и принадлежность папке.

### Community 51 - "ThemeHelper"
Cohesion: 0.23
Nodes (7): ElementTheme, List, Window, ThemeHelper, CurrentElementTheme, CurrentTheme, WeakReference

### Community 52 - "MainWindow"
Cohesion: 0.05
Nodes (33): AnalysisPage, AppWindow, AppWindowClosingEventArgs, DiffPage, LaunchActivatedEventArgs, AppTitleBar, NavAnalysis, NavDiff (+25 more)

### Community 53 - "WhitelistApp"
Cohesion: 0.24
Nodes (4): find_idat(), Ищет idat64.exe/idat.exe: параметр, config.yaml, env, Program Files, PATH., Окно настройки и запуска анализа импортов., WhitelistApp

### Community 54 - ".Parse"
Cohesion: 0.16
Nodes (8): Dictionary, Dictionary, HashSet, SqliteConnection, Task, DiffJson, JsonDictExtensions, JsonElement

### Community 55 - "_SfaLog"
Cohesion: 0.33
Nodes (4): _manpages_open(), Открывает БД man-pages: первый читаемый файл из списка кандидатов. Базы старой…, Журнал генерации СФ (sfa_debug.log рядом с отчётами) - аналог _log…, _SfaLog

### Community 56 - "PairTreeNodeViewModel"
Cohesion: 0.17
Nodes (11): FontWeight, Visibility, PairTreeNodeViewModel, IsFolder, IsSelected, LeafVisibility, Name, NodeWeight (+3 more)

### Community 57 - "AnalysisWorker"
Cohesion: 0.24
Nodes (4): CancellationTokenSource, IReadOnlyList, Task, AnalysisWorker

### Community 58 - "Path"
Cohesion: 0.13
Nodes (13): Path, LinuxReportsTest, Системность функций и теги модулей на синтетическом экспорте., Синтетический ELF-экспорт: системные, библиотечные и сырые вызовы., _write_export(), main(), _open_tar(), Распаковка man-страниц из архива корпуса в плоский каталог man*/. Поддержка:… (+5 more)

### Community 61 - "IDABatchToolWinUI.Models"
Cohesion: 0.19
Nodes (4): IDABatchToolWinUI.Workers, IDABatchToolWinUI.Pages, IDABatchToolWinUI.Controls, IDABatchToolWinUI.Models

### Community 62 - "ConfigService"
Cohesion: 0.26
Nodes (4): Dictionary, ConfigService, MiniYaml, YamlMapExtensions

### Community 63 - "ImportScan"
Cohesion: 0.24
Nodes (4): ImportedSymbol, ImportScan, Функция, импортируемая хотя бы одной базой., (модуль, импортов, белых, вне перечня, прочих) по убыванию импортов.

### Community 64 - "ThreadCardViewModel"
Cohesion: 0.20
Nodes (6): INotifyPropertyChanged, ThreadCardViewModel, ModuleText, ProgressText, StateText, Title

### Community 65 - "AGENTS.md — контекст проекта для ИИ-агентов (ZCode)"
Cohesion: 0.29
Nodes (6): AGENTS.md — контекст проекта для ИИ-агентов (ZCode), Грабли (проверено на этом коде), Зоны MOTW / SmartScreen (правило сборки поставки), О проекте, Сборка и запуск, Стандарты

### Community 66 - "IDABatchToolWinUI.Tests.csproj"
Cohesion: 0.40
Nodes (4): xunit.v3 (4.0.2), net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk

### Community 68 - ".ExportAsync"
Cohesion: 0.17
Nodes (10): Action, CancellationToken, Reason, Task, DiaphoraService, CancellationToken, Func, List (+2 more)

### Community 69 - "DiffPage"
Cohesion: 0.12
Nodes (6): Cur, DispatcherQueueTimer, Queue, DiffPage, IsBusy, TextBlock

### Community 71 - ".RunOnUi"
Cohesion: 0.20
Nodes (7): Action, Func, Action, DispatcherQueue, Func, Task, UiThread

### Community 72 - "generate_analysis_index"
Cohesion: 0.09
Nodes (26): get_category_description(), Словесное описание категории (пусто для неизвестной категории)., module_library_key(), Короткое имя библиотеки man-pages для модуля ('' - определить нельзя)., _category_description(), _classify_module(), _collect_own_system_libs(), generate_analysis_index() (+18 more)

### Community 75 - "TaskThreadCard"
Cohesion: 0.22
Nodes (9): Brush, Visibility, TaskThreadCard, BusyVisibility, CardBorder, FileName, FreeVisibility, IsBusy (+1 more)

### Community 77 - ".ProcessPostPairAsync"
Cohesion: 0.22
Nodes (8): Action, CancellationToken, Task, BinDiffService, Action, CancellationToken, Task, DiffPairProcessor

### Community 78 - "HtmlGenResult"
Cohesion: 0.13
Nodes (15): HtmlGenResult, CachedTotal, FoundCount, GeneratedCount, IndexPath, InputDir, Platform, ReportsDir (+7 more)

### Community 79 - ".ParseProgressLine"
Cohesion: 0.18
Nodes (9): Best, Total, Done, Partial, Percent, Remaining, Fact, DiffProcessRunnerTests (+1 more)

### Community 80 - "RoutedEventArgs"
Cohesion: 0.25
Nodes (3): DetailsButton, RoutedEventArgs, TaskManagerWindow

### Community 82 - "VersionCheckState"
Cohesion: 0.23
Nodes (6): CancellationToken, Task, VersionCheckResult, VersionCheckState, NoticeRead, Result

### Community 84 - ".RunAsync"
Cohesion: 0.33
Nodes (6): Action, CancellationToken, Process, ProcessStartInfo, Task, ProcessRunner

### Community 85 - "AppLog"
Cohesion: 0.19
Nodes (6): Exception, IEnumerable, IReadOnlyList, List, AppLog, LogDirectories

### Community 87 - "ProcessRunnerTests"
Cohesion: 0.49
Nodes (4): Fact, ProcessStartInfo, Task, ProcessRunnerTests

### Community 89 - ".RunScriptOnBaseAsync"
Cohesion: 0.56
Nodes (4): CancellationToken, Dictionary, IReadOnlyList, Task

### Community 92 - "InputScannerTests"
Cohesion: 0.48
Nodes (3): Fact, Task, InputScannerTests

### Community 93 - "Task"
Cohesion: 0.40
Nodes (4): Action, Func, Tag, Task

### Community 95 - "ProcessResult"
Cohesion: 0.40
Nodes (3): TimeSpan, ProcessResult, Success

### Community 96 - ".SafeFireAndForget"
Cohesion: 0.33
Nodes (4): Action, Exception, Task, TaskExtensions

### Community 97 - ".ShadowRect_Loaded"
Cohesion: 0.50
Nodes (3): PlatformInfoBar, ThreadsWarningBar, InfoBar

### Community 98 - ".ReadManPagesInfo"
Cohesion: 0.50
Nodes (3): Count, SizeMb, Versions

## Knowledge Gaps
- **224 isolated node(s):** `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile`, `MatchedFunctions`, `Unmatched1` (+219 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 661 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **11 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Path` connect `Path` to `manpages_build.py`, `FileItem`, `collect_imports`, `WhitelistApp`, `vipnet_ossl_whitelist.py`?**
  _High betweenness centrality (0.347) - this node is a cross-community bridge._
- **Why does `FileItem` connect `FileItem` to `AnalysisPage`, `Path`, `SfaPage`, `AnalysisStatus`?**
  _High betweenness centrality (0.341) - this node is a cross-community bridge._
- **Why does `LinuxReportsTest` connect `Path` to `system_modules.py`?**
  _High betweenness centrality (0.220) - this node is a cross-community bridge._
- **What connects `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile` to the rest of the system?**
  _224 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `HtmlGenWorker` be split into smaller, more focused modules?**
  _Cohesion score 0.14285714285714285 - nodes in this community are weakly interconnected._
- **Should `IdaRunner` be split into smaller, more focused modules?**
  _Cohesion score 0.11764705882352941 - nodes in this community are weakly interconnected._
- **Should `MonitorEntry` be split into smaller, more focused modules?**
  _Cohesion score 0.0531883632089333 - nodes in this community are weakly interconnected._