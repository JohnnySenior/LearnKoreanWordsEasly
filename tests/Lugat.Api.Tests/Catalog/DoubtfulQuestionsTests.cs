using System.Net;
using System.Net.Http.Json;
using Lugat.Api.Tests.Infrastructure;
using Lugat.Contracts;
using Lugat.Domain.Catalog;
using Lugat.Domain.Vocabulary;
using Lugat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lugat.Api.Tests.Catalog;

/// <summary>L-98: published questions the server's check doubts are listed for the admin.</summary>
public class DoubtfulQuestionsTests
{
    [Fact]
    public async Task A_question_with_an_unexplained_wrong_option_is_listed_for_the_admin_only()
    {
        await using var factory = new ApiFactory { AdminTelegramIds = [ApiFactory.UserB] };
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            await ApiFactory.PublishUnitAsync(scope.ServiceProvider, 1, [("아빠", "dada"), ("물", "suv")]);
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var words = await db.CatalogWords.OrderBy(w => w.OrderInUnit).ToListAsync();
            db.CatalogUsages.AddRange(
                new CatalogUsage
                {
                    Id = Guid.NewGuid(), CatalogWordId = words[0].Id, ContentVersion = words[0].ContentVersion,
                    Questions = [new UsageQuestion("Dadam hozir uyda yo‘q.", "___가 지금 집에 없어요.", "아빠", ["아버지", "엄마"], "Gap otasi haqida bo‘lgani uchun 아빠 to‘g‘ri, 엄마 noto‘g‘ri.")],
                },
                new CatalogUsage
                {
                    Id = Guid.NewGuid(), CatalogWordId = words[1].Id, ContentVersion = words[1].ContentVersion,
                    Questions = [new UsageQuestion("Suv iching.", "___을 마시세요.", "물", ["불"], "Ichiladigan narsa 물, 불 — olov.")],
                });
            await db.SaveChangesAsync();
        }

        var learner = await factory.SignedInClientAsync(ApiFactory.UserA);
        Assert.Equal(HttpStatusCode.Forbidden, (await learner.GetAsync("/api/admin/doubtful-questions")).StatusCode);

        var admin = await factory.SignedInClientAsync(ApiFactory.UserB);
        var doubtful = (await admin.GetFromJsonAsync<List<DoubtfulQuestionDto>>("/api/admin/doubtful-questions", ApiFactory.Json))!;

        var d = Assert.Single(doubtful); // the 물 question names its wrong option and is fine
        Assert.Equal(("A-1", "아빠", "아빠", ApiFactory.Unit(1)), (d.UnitLabel, d.Word, d.Answer, d.UnitId));
        Assert.Equal(["아버지"], d.Unexplained);
    }
}
