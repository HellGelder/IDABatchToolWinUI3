using System.Diagnostics;

namespace IDABatchToolWinUI.Diff;

/// <summary>
/// Фазы Diaphora: экспорт БД через idat (с пульсом) и сравнение БД через pythonw.
/// Перенос из DiffWorker при декомпозиции (пачка D) - поведение не менялось.
/// </summary>
public sealed class DiaphoraService
{
    private readonly DiffProcessRunner _proc;
    private readonly string _idatPath;
    private readonly string _diaphoraPath;
    private readonly Action<string>? _onError;

    public DiaphoraService(DiffProcessRunner proc, string idatPath, string diaphoraPath, Action<string>? onError = null)
    {
        _proc = proc;
        _idatPath = idatPath;
        _diaphoraPath = diaphoraPath;
        _onError = onError;
    }

    public async Task<(bool Ok, string? Reason)> ExportAsync(string i64Path, string outSqlite, string relKey, CancellationToken ct)
    {
        var psi = DiffProcessRunner.CreateIdatPsi(_idatPath);
        var env = psi.Environment;
        env["DIAPHORA_AUTO"] = "1";
        env["DIAPHORA_EXPORT_FILE"] = outSqlite;
        // Облегчённый профиль экспорта (перенос из исполнения 1): псевдокод-эвристики
        // работают, микрокод off - Hex-Rays вызывается один раз на функцию вместо двух.
        // Начиная с Diaphora 3.5.0 патчи get_value_for и export_microcode не нужны -
        // оба исправлены upstream (ast.literal_eval + чтение ключа export_microcode).
        env["DIAPHORA_USE_DECOMPILER"] = "1";
        env["DIAPHORA_EXPORT_MICROCODE"] = "0";
        env["DIAPHORA_FUNCTION_SUMMARIES_ONLY"] = "0";
        // Файл счётчиков экспорта: патч поставки пишет туда строки «Exported N out of M»,
        // пульс читает их и показывает «функций N/M» в GUI (stdout idat при
        // перенаправлении пуст, поэтому только файл).
        var progressFile = outSqlite + ".progress";
        try { if (File.Exists(progressFile)) File.Delete(progressFile); } catch { /* занят - перезапишется */ }
        env["DIAPHORA_PROGRESS_FILE"] = progressFile;

        // Для крупных файлов - как в исполнении 1: увеличенная виртуальная память,
        // отключение undo, отдельный лог IDA.
        if (DiffProcessRunner.IsLarge(i64Path))
        {
            psi.ArgumentList.Add("-dVPAGESIZE=16384");
            psi.ArgumentList.Add("-dUNDO_MAXSIZE=0");
            var idaLog = Path.Combine(Path.GetDirectoryName(outSqlite) ?? ".", Path.GetFileNameWithoutExtension(outSqlite) + ".ida.log");
            psi.ArgumentList.Add($"-L{idaLog}");
        }

        psi.ArgumentList.Add("-A");
        // Важно: без кавычек внутри аргумента - ProcessStartInfo.ArgumentList сам
        // экранирует путь; кавычки в значении ломали нахождение скрипта IDA.
        psi.ArgumentList.Add($"-S{_diaphoraPath}");
        psi.ArgumentList.Add(i64Path);

        var (rc, stdout, stderr) = await _proc.RunWithPulseAsync(psi, relKey, "экспорт", outSqlite, ct);
        // Файл счётчиков нужен только пока идёт экспорт - после завершения убираем.
        try { if (File.Exists(progressFile)) File.Delete(progressFile); } catch { /* не критично */ }
        if (rc == 0 && File.Exists(outSqlite)) return (true, null);
        return (false, DiffProcessRunner.DescribeProcFailure(rc, stdout, stderr, $"экспорт {Path.GetFileName(i64Path)}"));
    }

    public async Task<(bool Ok, string? Reason)> DiffAsync(string db1, string db2, string outSqlite, string relKey, CancellationToken ct)
    {
        var psi = new ProcessStartInfo
        {
            FileName = IDABatchToolWinUI.Services.AppConstants.PythonwPath,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        // Быстрый профиль дифа (перенос из исполнения 1): медленные, экспериментальные
        // и ненадёжные эвристики отключены. Таймаут эвристик не задаём - контроль
        // затяжных фаз ведёт пульс (ОЗУ процесса + размер БД, сталл 4 часа), как
        // и на экспорте. Нужен патч get_value_for в diaphora.py - без него
        // env-строки не приводятся к bool и флаги не работают.
        psi.Environment["DIAPHORA_SLOW_HEURISTICS"] = "0";
        psi.Environment["DIAPHORA_EXPERIMENTAL"] = "0";
        psi.Environment["DIAPHORA_UNRELIABLE"] = "0";
        // Прогресс диф-фазы в stdout (в вендоре log() уходит в stdout только с этой
        // переменной): «Matched X% of main binary functions (N out of M)» после
        // каждой эвристики и «Current results: Best/Partial» - их разбирает
        // DiffProcessRunner для пульса. Питон в пайпы пишет исправно (в отличие от idat).
        psi.Environment["DIAPHORA_LOG_PRINT"] = "1";

        psi.ArgumentList.Add(_diaphoraPath);
        psi.ArgumentList.Add(db1);
        psi.ArgumentList.Add(db2);
        psi.ArgumentList.Add("-o");
        psi.ArgumentList.Add(outSqlite);
        var (rc, stdout, stderr) = await _proc.RunWithPulseAsync(psi, relKey, "диф", outSqlite, ct);
        if (rc == 0 && File.Exists(outSqlite)) return (true, null);
        return (false, DiffProcessRunner.DescribeProcFailure(rc, stdout, stderr, "сравнение БД"));
    }
}
