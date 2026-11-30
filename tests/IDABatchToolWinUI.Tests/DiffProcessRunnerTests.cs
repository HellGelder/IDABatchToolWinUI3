using IDABatchToolWinUI.Diff;
using Xunit;

namespace IDABatchToolWinUI.Tests;

/// <summary>Разбор строк счётчиков экспорта Diaphora (файл DIAPHORA_PROGRESS_FILE,
/// формат патча поставки в diaphora_ida.py).</summary>
public sealed class DiffProcessRunnerTests
{
    [Fact]
    public void ProgressLine_ParsesCountersAndRemaining()
    {
        // Точный формат строки из патча поставки (одна строка, без переносов).
        var line = "Exported 423 function(s) out of 4398 total. " +
                   "Elapsed 0:07:11, remaining time ~0:12:30";

        var parsed = DiffProcessRunner.ParseProgressLine(line);

        Assert.NotNull(parsed);
        Assert.Equal(423, parsed.Value.Done);
        Assert.Equal(4398, parsed.Value.Total);
        Assert.Equal(TimeSpan.FromHours(0) + TimeSpan.FromMinutes(12) + TimeSpan.FromSeconds(30),
            parsed.Value.Remaining);
    }

    [Fact]
    public void ProgressLine_WithoutRemaining_ParsesCountersOnly()
    {
        var parsed = DiffProcessRunner.ParseProgressLine(
            "Exported 8 function(s) out of 819 total.");

        Assert.NotNull(parsed);
        Assert.Equal(8, parsed.Value.Done);
        Assert.Equal(819, parsed.Value.Total);
        Assert.Null(parsed.Value.Remaining);
    }

    [Fact]
    public void NonCounterLine_ReturnsNull()
    {
        Assert.Null(DiffProcessRunner.ParseProgressLine("[Diaphora: Mon Nov 30] INFO: Starting"));
        Assert.Null(DiffProcessRunner.ParseProgressLine(""));
        Assert.Null(DiffProcessRunner.ParseProgressLine(
            "Exported 5 function(s) out of 0 total")); // total=0 - не считаем
    }

    [Fact]
    public void CounterLine_InsideNoise_ChunkParseFindsIt()
    {
        // Stdout-буфер: строка приходит в куске с мусором вокруг.
        var chunk = "IDA log noise\r\n[Diaphora] Exported 16 function(s) out of 819 total. " +
                    "Elapsed 0:00:03, remaining time ~0:03:01\r\nmore noise";

        var parsed = DiffProcessRunner.ParseProgressLine(chunk);

        Assert.NotNull(parsed);
        Assert.Equal(16, parsed.Value.Done);
        Assert.Equal(819, parsed.Value.Total);
    }

    [Fact]
    public void MatchedLine_ParsesPercentAndCounts()
    {
        // Точный формат из вендора diaphora.py show_summary()
        // ("Matched %1.2f%% of main binary functions (%d out of %d)").
        var parsed = DiffProcessRunner.ParseMatchedLine(
            "Matched 7.71% of main binary functions (340 out of 4398)");

        Assert.NotNull(parsed);
        Assert.Equal(7.71, parsed.Value.Percent, precision: 2);
        Assert.Equal(340, parsed.Value.Done);
        Assert.Equal(4398, parsed.Value.Total);
    }

    [Fact]
    public void MatchedLine_Noise_ReturnsNull()
    {
        Assert.Null(DiffProcessRunner.ParseMatchedLine("Matched nothing today"));
        Assert.Null(DiffProcessRunner.ParseMatchedLine(
            "Matched 7.71% of main binary functions (340 out of 0)")); // total=0 - не считаем
        Assert.Null(DiffProcessRunner.ParseMatchedLine(""));
    }

    [Fact]
    public void ResultsLine_ParsesBestPartialUnreliable()
    {
        var parsed = DiffProcessRunner.ParseResultsLine(
            "Current results: Best 300, Partial 40, Unreliable 4");

        Assert.NotNull(parsed);
        Assert.Equal(300, parsed.Value.Best);
        Assert.Equal(40, parsed.Value.Partial);
        Assert.Equal(4, parsed.Value.Unreliable);
    }

    [Fact]
    public void ResultsLine_Noise_ReturnsNull()
    {
        Assert.Null(DiffProcessRunner.ParseResultsLine("Current results: none"));
        Assert.Null(DiffProcessRunner.ParseResultsLine(""));
    }

    [Fact]
    public void DiffPhaseLines_InsideNoise_ChunkParseFindsLastMatched()
    {
        // Хвост stdout-буфера: в куске два итога - берётся последний.
        var chunk = "noise\r\nMatched 1.00% of main binary functions (10 out of 1000)\r\n" +
                    "Current results: Best 5, Partial 3, Unreliable 2\r\n" +
                    "Matched 7.71% of main binary functions (771 out of 10000)\r\nnoise";

        var parsed = DiffProcessRunner.ParseMatchedLine(chunk);
        Assert.NotNull(parsed);
        Assert.Equal(771, parsed.Value.Done);

        var results = DiffProcessRunner.ParseResultsLine(chunk);
        Assert.NotNull(results);
        Assert.Equal(5, results.Value.Best);
    }
}
