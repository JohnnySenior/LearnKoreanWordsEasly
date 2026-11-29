using Lugat.Contracts;
using Lugat.Web.Services;

namespace Lugat.Web.Shared;

/// <summary>
/// L-95: chart points from the 8-week insights, shared by the teacher's learner page (L-73) and the learner's own
/// /natijalar, so both draw the same numbers the same way.
/// </summary>
public static class InsightPoints
{
    /// <summary>One bar a week: "{week start} haftasi: {N} {unit}".</summary>
    public static IReadOnlyList<TrendChart.TrendPoint> Weekly(IReadOnlyList<WeekPointDto> weeks, Func<WeekPointDto, int> value, string unit) =>
        weeks.Select(w => new TrendChart.TrendPoint(Format.Day(w.WeekStart), value(w), $"{Format.Day(w.WeekStart)} haftasi: {value(w)} {unit}")).ToList();

    /// <summary>One point a unit test: "{unit} · {day month}: {N}%".</summary>
    public static IReadOnlyList<ScoreChart.ScorePoint> Tests(IReadOnlyList<TestPointDto> tests) =>
        tests.Select(t => new ScoreChart.ScorePoint(t.At, t.Percent, $"{t.Unit ?? "Test"} · {Format.DayMonth(t.At)}: {t.Percent}%")).ToList();
}
