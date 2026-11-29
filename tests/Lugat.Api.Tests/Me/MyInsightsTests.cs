using System.Net;
using System.Net.Http.Json;
using Lugat.Api.Tests.Infrastructure;
using Lugat.Api.Tests.Teaching;
using Lugat.Contracts;
using Lugat.Domain.Catalog;
using Lugat.Domain.Learning;
using Lugat.Domain.Testing;
using Lugat.Domain.Users;
using Lugat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lugat.Api.Tests.Me;

/// <summary>
/// L-95: the learner's own 8 weeks and unit tests on /natijalar — the teacher's numbers for one learner, without a
/// group or flags. ApiFactory starts on Tuesday 1 September 2026, 09:00 in Seoul.
/// </summary>
public class MyInsightsTests
{
    private const long Learner = 7101;
    private const long Other = 7102;
    private const long Teacher = 7103;

    private static readonly TimeSpan Seoul = TimeSpan.FromHours(9);

    private static DateTimeOffset At(int month, int day, int hour, int minute = 0, int second = 0) =>
        new DateTimeOffset(2026, month, day, hour, minute, second, Seoul).ToUniversalTime();

    private static ApiFactory NewFactory() => new() { Premium = false };

    private static async Task<T> OkAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.StatusCode == HttpStatusCode.OK, $"{response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<T>(ApiFactory.Json))!;
    }

    private static async Task SeedAsync(ApiFactory factory, Func<AppDbContext, Task> seed)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await seed(db);
        await db.SaveChangesAsync();
    }

    private static ReviewEvent Review(Guid owner, Card card, DateTimeOffset at) => new()
    {
        Id = Guid.NewGuid(), OwnerId = owner, CardId = card.Id, LearningItemId = card.LearningItemId, Direction = card.Direction,
        Answer = ReviewAnswer.Easy, OccurredAt = at,
    };

    /// <summary>A finished test of 100 questions, so any whole percent can be scored.</summary>
    private static TestRun Test(Guid owner, int percent, DateTimeOffset finished, TestPurpose purpose = TestPurpose.UnitFinal, CatalogLevel? level = null) => new()
    {
        Id = Guid.NewGuid(), OwnerId = owner, Title = "Test", Status = TestRunStatus.Finished, Purpose = purpose, Level = level,
        Questions = [.. Enumerable.Range(0, 100).Select(i => new TestQuestion(i, TestQuestionKind.WordMeaning, "?", null, null, ["a", "b"], "a", null, null, null, false))],
        Answers = [.. Enumerable.Range(0, 100).Select(i => new TestAnswer(i, i < percent ? "a" : "b", i < percent, null, finished))],
        CreatedAt = finished.AddMinutes(-5), FinishedAt = finished,
    };

    /// <summary>The learner's two cards reviewed over two weeks, and another learner's reviews in the same weeks.</summary>
    private static async Task<Guid> ReviewsAsync(ApiFactory factory)
    {
        await factory.AddWordsAsync(Learner, 1, ApiFactory.Words("가", 2));
        await factory.AddWordsAsync(Other, 1, ApiFactory.Words("나", 2)); // the same unit A-1: the same two words
        var me = await TeachingTests.UserIdAsync(factory, Learner);
        var other = await TeachingTests.UserIdAsync(factory, Other);
        await SeedAsync(factory, async db =>
        {
            var mine = await db.Cards.Where(c => c.OwnerId == me).OrderBy(c => c.Id).Take(2).ToListAsync();
            var theirs = await db.Cards.Where(c => c.OwnerId == other).OrderBy(c => c.Id).Take(3).ToListAsync();
            db.ReviewEvents.AddRange(
                // Week of Monday 31 August: card one three times (once a week counts), card two once.
                Review(me, mine[0], At(9, 1, 10)),
                Review(me, mine[0], At(9, 3, 21)),
                Review(me, mine[0], At(9, 6, 23, 59, 59)),
                Review(me, mine[1], At(9, 2, 8)),
                // The next week starts at Monday 00:00 in Seoul.
                Review(me, mine[0], At(9, 7, 0)));
            db.ReviewEvents.AddRange(theirs.Select(c => Review(other, c, At(9, 2, 12))));
        });
        factory.Time.SetUtcNow(At(9, 8, 12));
        return me;
    }

    [Fact]
    public async Task Without_signing_in_there_is_nothing()
    {
        await using var factory = NewFactory();
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().GetAsync("/api/progress/insights")).StatusCode);
    }

    [Fact]
    public async Task A_learner_without_a_group_gets_8_weeks_of_their_own_reviews_once_a_card_a_week()
    {
        await using var factory = NewFactory();
        await ReviewsAsync(factory);
        var client = await factory.SignedInClientAsync(Learner);

        var mine = await OkAsync<MyInsightsDto>(await client.GetAsync("/api/progress/insights"));

        Assert.Equal(8, mine.Weeks.Count);
        Assert.Equal((new DateOnly(2026, 7, 20), new DateOnly(2026, 9, 7)), (mine.Weeks[0].WeekStart, mine.Weeks[7].WeekStart));
        Assert.Equal(2, mine.Weeks[6].Reviewed); // two cards, not four answers; the other learner's three are not here
        Assert.Equal(1, mine.Weeks[7].Reviewed);
        Assert.All(mine.Weeks.Take(6), w => Assert.Equal(0, w.Reviewed));
        Assert.Empty(mine.Tests);
        Assert.Equal(80, mine.PassPercent);

        var other = await OkAsync<MyInsightsDto>(await (await factory.SignedInClientAsync(Other)).GetAsync("/api/progress/insights"));
        Assert.Equal(3, other.Weeks[6].Reviewed); // and the other way round
        Assert.Equal(0, other.Weeks[7].Reviewed);
    }

    [Fact]
    public async Task Unit_tests_come_oldest_first_without_practice_tests_and_the_level_exam_is_named()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        await factory.SignedInClientAsync(Other);
        var me = await TeachingTests.UserIdAsync(factory, Learner);
        var other = await TeachingTests.UserIdAsync(factory, Other);
        await SeedAsync(factory, db =>
        {
            db.TestRuns.AddRange(
                Test(me, 90, At(8, 28, 10)),
                Test(me, 70, At(8, 20, 10), TestPurpose.UnitSkip),
                Test(me, 40, At(8, 25, 10), TestPurpose.Practice), // a practice test is not a unit test
                Test(me, 86, At(8, 30, 10), TestPurpose.LevelPlacement, CatalogLevel.B),
                Test(other, 10, At(8, 29, 10)));
            return Task.CompletedTask;
        });

        var mine = await OkAsync<MyInsightsDto>(await client.GetAsync("/api/progress/insights"));

        Assert.Equal([70, 90, 86], mine.Tests.Select(t => t.Percent));
        Assert.Equal([At(8, 20, 10), At(8, 28, 10), At(8, 30, 10)], mine.Tests.Select(t => t.At));
        Assert.Equal("B darajani ochish imtihoni", mine.Tests[^1].Unit); // not the unit it opens (L-90)
    }

    [Fact]
    public async Task The_learner_sees_the_same_weeks_and_tests_as_their_teacher_without_flags()
    {
        await using var factory = NewFactory();
        var teacher = await factory.SignedInClientAsync(Teacher, "Ustoz");
        await TeachingTests.GrantAsync(factory, Teacher, UserRoles.Teacher);
        var group = await OkAsync<TeacherGroupDto>(await teacher.PostAsJsonAsync("/api/teacher/groups", new CreateGroupRequest(Guid.NewGuid(), "Seul"), ApiFactory.Json));
        var learner = await factory.SignedInClientAsync(Learner);
        await OkAsync<MyGroupDto>(await learner.PostAsync($"/api/groups/join/{group.InviteCode}", null));
        var me = await ReviewsAsync(factory);
        await SeedAsync(factory, db =>
        {
            db.TestRuns.AddRange(Test(me, 95, At(9, 2, 10)), Test(me, 60, At(9, 4, 10)));
            return Task.CompletedTask;
        });

        learner = await factory.SignedInClientAsync(Learner); // fresh tokens: the clock moved (signing in marks today active)
        teacher = await factory.SignedInClientAsync(Teacher, "Ustoz");
        var seen = await OkAsync<StudentInsightsDto>(await teacher.GetAsync($"/api/teacher/students/{me}/insights"));
        var mine = await OkAsync<MyInsightsDto>(await learner.GetAsync("/api/progress/insights"));

        Assert.Equal(seen.Weeks, mine.Weeks);
        Assert.Equal(seen.Tests, mine.Tests);
        Assert.NotEmpty(seen.Flags); // the score drop the teacher sees…
        var json = await (await learner.GetAsync("/api/progress/insights")).Content.ReadAsStringAsync();
        Assert.DoesNotContain("flags", json, StringComparison.OrdinalIgnoreCase); // …never reaches the learner
    }
}
