# Graph Report - IDABatchToolWinUI3  (2026-12-02)

## Corpus Check
- 106 files · ~154,366 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 9 file(s) not represented in the graph (top: (none) 3, .props 1, .appxmanifest 1)

## Summary
- 1942 nodes · 3861 edges · 94 communities (83 shown, 7 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 117 edges (avg confidence: 0.83)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `bf677a8e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- .Enrich
- SfaPage
- IdaRunner
- .WarnAsync
- MonitorEntry
- .FindExecutables
- DirectoriesDiffServiceTests
- export_data.py
- AppConfig
- SettingsPage
- system_modules.py
- ArtifactValidatorTests
- Page
- report_bridge.py
- .StartAnalysisAsync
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
- DirectoriesDiffService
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
- DiffJson
- _SfaLog
- .StartComparisonAsync
- AnalysisWorker
- Path
- IDABatchToolWinUI.Models
- ConfigService
- ImportScan
- ThreadCardViewModel
- AGENTS.md — контекст проекта для ИИ-агентов (ZCode)
- IDABatchToolWinUI.Tests.csproj
- IDABatchToolWinUI.Services
- .Save
- DiffPage
- LibraryMatchingTest
- .Run
- generate_analysis_index
- TaskThreadCard
- AppNotifier.cs
- .ProcessPostPairAsync
- .Run
- ToolLocator
- RoutedEventArgs
- rebuild_data
- .ComparePair
- .SafeFireAndForget
- .RunAsync
- AppLog
- List
- ProcessRunnerTests
- InputScannerTests
- .RunPass
- .ExtractArchiveAsync
- DirsDiffStats
- EntryKind
- .ReadManPagesInfo

## God Nodes (most connected - your core abstractions)
1. `DiffPage` - 77 edges
2. `IDABatchToolWinUI.Services` - 55 edges
3. `Page` - 47 edges
4. `SfaPage` - 42 edges
5. `AnalysisPage` - 41 edges
6. `run_generate()` - 39 edges
7. `DirectoriesDiffService` - 36 edges
8. `DiffWorker` - 36 edges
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

## Communities (94 total, 7 thin omitted)

### Community 0 - ".Enrich"
Cohesion: 0.20
Nodes (11): Action, Dictionary, HashSet, IEnumerable, List, Tag, DiffJsonEnricher, I1 (+3 more)

### Community 1 - "SfaPage"
Cohesion: 0.06
Nodes (36): Msg, Action, DispatcherQueueTimer, Func, List, RoutedEventArgs, Tag, Task (+28 more)

### Community 2 - "IdaRunner"
Cohesion: 0.13
Nodes (16): Action, CancellationToken, DateTime, Dictionary, IEnumerable, IReadOnlyList, Task, IdaRunner (+8 more)

### Community 3 - ".WarnAsync"
Cohesion: 0.20
Nodes (10): ContentDialogResult, ContentDialog, ContentDialog, IReadOnlyList, Task, TextBox, Window, UiDialogs (+2 more)

### Community 4 - "MonitorEntry"
Cohesion: 0.05
Nodes (43): DateTime, IEnumerable, IReadOnlyList, List, AnalysisMonitor, IsSessionActive, MaxWorkers, MonitorEntry (+35 more)

### Community 5 - ".FindExecutables"
Cohesion: 0.12
Nodes (13): IReadOnlyDictionary, PlatformDef, IEnumerable, PlatformDef, PlatformInfo, Keys, IEnumerable, List (+5 more)

### Community 6 - "DirectoriesDiffServiceTests"
Cohesion: 0.18
Nodes (8): Diff, Log, Stats, Fact, IReadOnlyList, List, Task, DirectoriesDiffServiceTests

### Community 7 - "export_data.py"
Cohesion: 0.07
Nodes (43): Any, _compute_file_hashes(), _decompile_function(), _elf_flag_names(), _elf_meta_template(), export_to_json(), callback(), _extract_framework_name() (+35 more)

### Community 8 - "AppConfig"
Cohesion: 0.15
Nodes (12): AppConfig, BindiffExecutable, DefaultInputDir, DiffAddAnalysis, IdaExecutable, LogLevel, MaxIda, Theme (+4 more)

### Community 9 - "SettingsPage"
Cohesion: 0.22
Nodes (4): IEnumerable, RoutedEventArgs, Task, SettingsPage

### Community 10 - "system_modules.py"
Cohesion: 0.05
Nodes (45): _build_category_key_map(), get_module_category(), get_module_category_and_description(), _manpages_lib_dict(), Логика классификации и группировка модулей по категориям. Linux / Android…, Возвращает категорию и описание категории (используется в отчётах). Поиск по…, Возвращает короткое название категории модуля (или пустую строку). Быстрая…, Строит и кэширует отображение «ключ модуля → категория». Приоритет задаётся… (+37 more)

### Community 11 - "ArtifactValidatorTests"
Cohesion: 0.20
Nodes (3): ArtifactValidator, Fact, ArtifactValidatorTests

### Community 12 - "Page"
Cohesion: 0.05
Nodes (57): AddAnalysisToggle, BindiffInfoButton, BindiffTip, BindiffTipText, BrowseLeftButton, BrowseOutputButton, BrowseRightButton, CancelDiffButton (+49 more)

### Community 13 - "report_bridge.py"
Cohesion: 0.06
Nodes (64): _back_link(), _build_internal_set(), build_sfa_index(), _cancel_requested(), _collect_export_jsons(), emit_error(), emit_progress(), emit_result() (+56 more)

### Community 14 - ".StartAnalysisAsync"
Cohesion: 0.25
Nodes (3): Action, Func, Task

### Community 15 - "JobObject"
Cohesion: 0.10
Nodes (17): IDisposable, IO_COUNTERS, JOBOBJECT_BASIC_LIMIT_INFORMATION, JOBOBJECT_EXTENDED_LIMIT_INFORMATION, IReadOnlyList, ArtifactCleanup, DllImport, IntPtr (+9 more)

### Community 16 - "VersionCheckService"
Cohesion: 0.08
Nodes (19): AssemblyInformationalVersionAttribute, CancellationToken, Regex, Task, TimeSpan, VersionCheckResult, VersionCheckService, CurrentVersion (+11 more)

### Community 17 - "AnalysisPage"
Cohesion: 0.23
Nodes (4): DispatcherQueueTimer, List, AnalysisPage, IsBusy

### Community 18 - "Page"
Cohesion: 0.09
Nodes (29): BrowseDirButton, CancelButton, CleanupCheck, DeleteJsonCheck, DetailsButton, ErrorLogTextBox, GenerateHtmlButton, InputDirTextBox (+21 more)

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
Cohesion: 0.06
Nodes (33): Best, Action, CancellationToken, Task, BinDiffService, Action, CancellationToken, Reason (+25 more)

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
Cohesion: 0.20
Nodes (16): _base_stem(), _details(), _esc(), is_export_source(), main(), _module_table(), ViPNet OSSL — белый перечень по таблицам импорта. Утилита пакета IDA Batch…, Имя базы без служебных суффиксов: ``.i64``, ``.idb``, ``.export.json``. (+8 more)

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
Nodes (14): DirScanResult, IList, INotifyPropertyChanged, PairRowViewModel, IsSelected, Pair, RelKey, SizeText (+6 more)

### Community 36 - ".GitStartAsync"
Cohesion: 0.15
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

### Community 41 - "DirectoriesDiffService"
Cohesion: 0.12
Nodes (10): EnumerationOptions, ConcurrentDictionary, IEnumerable, Queue, Regex, Task, DirectoriesDiffService, ModuleInfo (+2 more)

### Community 42 - ".GitGenerateReportAsync"
Cohesion: 0.25
Nodes (4): IReadOnlyList, GitDiffReportService, ModuleManifestEntry, HasDiff

### Community 43 - "FileItem"
Cohesion: 0.20
Nodes (11): FileItem, ExpectedI64Path, Name, Size, Status, ScanResult, IReadOnlyList, List (+3 more)

### Community 44 - "DiffTaskRowViewModel"
Cohesion: 0.05
Nodes (30): FontWeight, DateTime, TimeSpan, Visibility, DiffTaskRowViewModel, BindiffDisplay, BindiffRaw, Cpu (+22 more)

### Community 45 - "collect_imports"
Cohesion: 0.12
Nodes (15): collect_imports(), run_one(), _db_files_for(), _imports_via_ida(), _iter_units(), normalize_symbol(), Приводит импортируемое имя к виду словарей. Снимает ``__imp_`` (MSVC), версию…, Обработанная база (или осиротевший export.json). (+7 more)

### Community 46 - "IDABatchToolWinUI.csproj"
Cohesion: 0.25
Nodes (7): net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk, CommunityToolkit.WinUI.Controls.Sizers (8.2.251219), Microsoft.Windows.SDK.BuildTools (10.0.28000.2705), Microsoft.Windows.SDK.BuildTools.WinApp (0.6.1), Microsoft.WindowsAppSDK (2.4.0)

### Community 47 - ".WriteJson"
Cohesion: 0.28
Nodes (6): Dictionary, Dictionary, Fact, List, SqliteConnection, DiffParserTests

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
Nodes (32): AnalysisPage, AppWindow, AppWindowClosingEventArgs, DiffPage, LaunchActivatedEventArgs, AppTitleBar, NavAnalysis, NavDiff (+24 more)

### Community 53 - "WhitelistApp"
Cohesion: 0.24
Nodes (4): find_idat(), Ищет idat64.exe/idat.exe: параметр, config.yaml, env, Program Files, PATH., Окно настройки и запуска анализа импортов., WhitelistApp

### Community 54 - "DiffJson"
Cohesion: 0.18
Nodes (7): Dictionary, HashSet, SqliteConnection, Task, DiffJson, JsonDictExtensions, JsonElement

### Community 55 - "_SfaLog"
Cohesion: 0.33
Nodes (4): _manpages_open(), Открывает БД man-pages: первый читаемый файл из списка кандидатов. Базы старой…, Журнал генерации СФ (sfa_debug.log рядом с отчётами) - аналог _log…, _SfaLog

### Community 56 - ".StartComparisonAsync"
Cohesion: 0.22
Nodes (4): Action, Func, RoutedEventArgs, Task

### Community 57 - "AnalysisWorker"
Cohesion: 0.33
Nodes (4): CancellationTokenSource, IReadOnlyList, Task, AnalysisWorker

### Community 58 - "Path"
Cohesion: 0.18
Nodes (8): Path, LinuxReportsTest, Системность функций и теги модулей на синтетическом экспорте., Синтетический ELF-экспорт: системные, библиотечные и сырые вызовы., _write_export(), main(), _open_tar(), Распаковка man-страниц из архива корпуса в плоский каталог man*/. Поддержка:…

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
Cohesion: 0.17
Nodes (7): ThreadCardViewModel, ModuleText, ProgressText, Side1Text, Side2Text, StateText, Title

### Community 65 - "AGENTS.md — контекст проекта для ИИ-агентов (ZCode)"
Cohesion: 0.29
Nodes (6): AGENTS.md — контекст проекта для ИИ-агентов (ZCode), Грабли (проверено на этом коде), Зоны MOTW / SmartScreen (правило сборки поставки), О проекте, Сборка и запуск, Стандарты

### Community 66 - "IDABatchToolWinUI.Tests.csproj"
Cohesion: 0.40
Nodes (4): xunit.v3 (4.0.2), net9.0-windows10.0.26100.0, Microsoft.Data.Sqlite (8.0.10), Microsoft.NET.Sdk

### Community 69 - "DiffPage"
Cohesion: 0.11
Nodes (8): Page, HeaderCheckBox, Cur, DispatcherQueueTimer, Queue, DiffPage, IsBusy, TextBlock

### Community 71 - ".Run"
Cohesion: 0.20
Nodes (7): Action, Func, Action, DispatcherQueue, Func, Task, UiThread

### Community 72 - "generate_analysis_index"
Cohesion: 0.09
Nodes (26): get_category_description(), Словесное описание категории (пусто для неизвестной категории)., module_library_key(), Короткое имя библиотеки man-pages для модуля ('' - определить нельзя)., _category_description(), _classify_module(), _collect_own_system_libs(), generate_analysis_index() (+18 more)

### Community 75 - "TaskThreadCard"
Cohesion: 0.22
Nodes (9): Brush, Visibility, TaskThreadCard, BusyVisibility, CardBorder, FileName, FreeVisibility, IsBusy (+1 more)

### Community 77 - ".ProcessPostPairAsync"
Cohesion: 0.19
Nodes (9): Action, CancellationToken, Task, DiffPairProcessor, CancellationToken, Task, ExportJsonService, Primary (+1 more)

### Community 78 - ".Run"
Cohesion: 0.22
Nodes (7): excluded, newFiles, oldFiles, Action, CancellationToken, Dictionary, IReadOnlyList

### Community 80 - "RoutedEventArgs"
Cohesion: 0.20
Nodes (5): PlatformInfoBar, ThreadsWarningBar, RoutedEventArgs, TaskManagerWindow, InfoBar

### Community 81 - "rebuild_data"
Cohesion: 0.22
Nodes (8): _parse_whitelist(), _pe_exports(), Имена из таблицы экспорта PE-файла., {функция: раздел} по оглавлению PDF., Текстовое представление словаря для блока DATA., Перегенерирует блок словарей в этом же файле., rebuild_data(), render_data_dict()

### Community 82 - ".ComparePair"
Cohesion: 0.17
Nodes (7): chunk, EntryKind, FileStream, hash, isBinary, kind, lines

### Community 83 - ".SafeFireAndForget"
Cohesion: 0.33
Nodes (4): Action, Exception, Task, TaskExtensions

### Community 84 - ".RunAsync"
Cohesion: 0.19
Nodes (9): Action, CancellationToken, Process, ProcessStartInfo, Task, TimeSpan, ProcessResult, Success (+1 more)

### Community 85 - "AppLog"
Cohesion: 0.15
Nodes (8): Exception, IEnumerable, IReadOnlyList, List, AppLog, LogDirectories, Fact, AppLogTests

### Community 86 - "List"
Cohesion: 0.58
Nodes (4): A, B, Kind, List

### Community 87 - "ProcessRunnerTests"
Cohesion: 0.49
Nodes (4): Fact, ProcessStartInfo, Task, ProcessRunnerTests

### Community 92 - "InputScannerTests"
Cohesion: 0.48
Nodes (3): Fact, Task, InputScannerTests

### Community 93 - ".RunPass"
Cohesion: 0.33
Nodes (4): CancellationToken, Func, List, Task

### Community 95 - "DirsDiffStats"
Cohesion: 0.47
Nodes (4): DirsDiffStats, HasErrors, ModuleOutcome, ModuleRunResult

### Community 96 - "EntryKind"
Cohesion: 0.33
Nodes (6): EntryKind, Added, BinaryDiffer, Candidate, Deleted, Same

### Community 98 - ".ReadManPagesInfo"
Cohesion: 0.50
Nodes (3): Count, SizeMb, Versions

## Knowledge Gaps
- **226 isolated node(s):** `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile`, `MatchedFunctions`, `Unmatched1` (+221 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 668 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **7 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Path` connect `Path` to `manpages_build.py`, `FileItem`, `collect_imports`, `rebuild_data`, `WhitelistApp`, `vipnet_ossl_whitelist.py`?**
  _High betweenness centrality (0.355) - this node is a cross-community bridge._
- **Why does `FileItem` connect `FileItem` to `AnalysisPage`, `Path`, `SfaPage`, `AnalysisStatus`?**
  _High betweenness centrality (0.348) - this node is a cross-community bridge._
- **Why does `LinuxReportsTest` connect `Path` to `system_modules.py`?**
  _High betweenness centrality (0.217) - this node is a cross-community bridge._
- **What connects `ConfigStore`, `IDABatchToolWinUI.Controls`, `StageFile` to the rest of the system?**
  _226 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `SfaPage` be split into smaller, more focused modules?**
  _Cohesion score 0.05719298245614035 - nodes in this community are weakly interconnected._
- **Should `IdaRunner` be split into smaller, more focused modules?**
  _Cohesion score 0.13105413105413105 - nodes in this community are weakly interconnected._
- **Should `MonitorEntry` be split into smaller, more focused modules?**
  _Cohesion score 0.053297199638663056 - nodes in this community are weakly interconnected._