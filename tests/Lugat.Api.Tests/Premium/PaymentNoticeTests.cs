using System.Net;
using System.Net.Http.Json;
using Lugat.Api.Tests.Infrastructure;
using Lugat.Api.Tests.Me;
using Lugat.Contracts;
using Lugat.Domain.Premium;
using Lugat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lugat.Api.Tests.Premium;

/// <summary>L-97: "To‘lovni yubordim" on the Premium page and the admin's queue of payment notices.</summary>
public class PaymentNoticeTests
{
    private const long Learner = ApiFactory.UserA;
    private const long Admin = ApiFactory.UserB;
    private const long OwnerChat = 777001;

    private readonly FakeMessenger _telegram = new();

    private ApiFactory NewFactory(bool notify = true)
    {
        var factory = new ApiFactory { Premium = false, AdminTelegramIds = [Admin], Messenger = _telegram };
        if (notify)
        {
            factory.Settings["Payments:NotifyTelegramChatId"] = OwnerChat.ToString();
        }

        return factory;
    }

    private static SendPaymentNoticeRequest Notice(string name = "Dilnoza Karimova", SubscriptionPlan plan = SubscriptionPlan.Monthly,
        Currency currency = Currency.Uzs, string? promo = null, bool yesterday = false) => new(plan, currency, promo, name, yesterday);

    private static async Task<T> OkAsync<T>(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, $"{response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<T>(ApiFactory.Json))!;
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, SendPaymentNoticeRequest request) =>
        client.PostAsJsonAsync("/api/premium/notice", request, ApiFactory.Json);

    private static async Task<PremiumStatusDto> StatusAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<PremiumStatusDto>("/api/me/premium", ApiFactory.Json))!;

    private static async Task<List<AdminPaymentNoticeDto>> PendingAsync(HttpClient admin) =>
        (await admin.GetFromJsonAsync<List<AdminPaymentNoticeDto>>("/api/admin/payment-notices", ApiFactory.Json))!;

    [Fact]
    public async Task A_notice_shows_on_the_status_and_sending_again_updates_it()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);

        var first = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
        Assert.Equal((PaymentNoticeStatus.Pending, 29000, Currency.Uzs), (first.Status, first.Amount, first.Currency));
        var status = await StatusAsync(client);
        Assert.Equal(first.Id, status.Notice!.Id);

        var second = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice("  Dilnoza   K. ", SubscriptionPlan.Quarterly)));
        Assert.Equal(first.Id, second.Id); // the same notice, not a second one
        Assert.Equal(("Dilnoza K.", SubscriptionPlan.Quarterly, 69000), (second.SenderName, second.Plan, second.Amount));

        await using var scope = factory.Services.CreateAsyncScope();
        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<AppDbContext>().PaymentNotices.CountAsync());
        // The owner hears about it in Telegram; "Ko‘rish" opens the payments page.
        Assert.Equal(2, _telegram.Sent.Count(m => m.ChatId == OwnerChat));
        Assert.StartsWith("Yangi to‘lov xabari: Dilnoza Karimova, 29 000 so‘m, kod L-", _telegram.Sent[0].Text);
        Assert.Equal("admin/tolovlar", _telegram.Paths[0]);
    }

    [Fact]
    public async Task The_price_is_the_servers_with_the_promo_discount_and_a_bad_name_or_code_is_refused()
    {
        await using var factory = NewFactory();
        var admin = await factory.SignedInClientAsync(Admin);
        await OkAsync<PromoCodeDto>(await admin.PostAsJsonAsync("/api/admin/promo-codes", new CreatePromoCodeRequest("ustoz10", 10, null, null, null), ApiFactory.Json));
        var client = await factory.SignedInClientAsync(Learner);

        var notice = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice(currency: Currency.Krw, promo: "USTOZ10")));
        Assert.Equal((4500, "USTOZ10"), (notice.Amount, notice.PromoCode)); // 5 000 ₩ − 10%; the request carries no amount at all

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await SendAsync(client, Notice(promo: "YOQ"))).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await SendAsync(client, Notice("D"))).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await SendAsync(client, Notice(new string('a', 61)))).StatusCode);
    }

    [Fact]
    public async Task At_most_five_sends_a_day()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        for (var i = 0; i < 5; i++)
        {
            await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
        }

        var sixth = await SendAsync(client, Notice());
        Assert.Equal(HttpStatusCode.TooManyRequests, sixth.StatusCode);
        Assert.Contains("ko‘p yubordingiz", await sixth.Content.ReadAsStringAsync());

        factory.Time.Advance(TimeSpan.FromDays(1));
        client = await factory.SignedInClientAsync(Learner);
        await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
    }

    [Fact]
    public async Task A_learner_cannot_use_the_admin_queue()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        var notice = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));

        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/admin/payment-notices")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/confirm", new ConfirmPaymentNoticeRequest(1, null), ApiFactory.Json)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/dismiss", new DismissPaymentNoticeRequest("yo‘q"), ApiFactory.Json)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await factory.CreateClient().PostAsJsonAsync("/api/premium/notice", Notice(), ApiFactory.Json)).StatusCode);
    }

    [Fact]
    public async Task Confirming_records_one_payment_and_Premium_even_when_clicked_twice()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        var notice = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice(yesterday: true)));
        var admin = await factory.SignedInClientAsync(Admin);
        var queued = Assert.Single(await PendingAsync(admin));
        Assert.Equal((notice.Id, 29000, true), (queued.Id, queued.Amount, queued.PaidYesterday));

        var first = await OkAsync<PaymentDto>(await admin.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/confirm", new ConfirmPaymentNoticeRequest(28000, null), ApiFactory.Json));
        var again = await OkAsync<PaymentDto>(await admin.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/confirm", new ConfirmPaymentNoticeRequest(28000, null), ApiFactory.Json));

        Assert.Equal(first.Id, again.Id);
        Assert.Equal((notice.Id, 28000, Currency.Uzs), (first.Id, first.Amount, first.Currency)); // the admin changed the amount
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(1, await db.Payments.CountAsync());
            Assert.Equal(1, await db.Subscriptions.CountAsync());
            var stored = await db.PaymentNotices.SingleAsync();
            Assert.Equal((PaymentNoticeStatus.Confirmed, (Guid?)first.Id), (stored.Status, stored.PaymentId));
        }

        var status = await StatusAsync(client);
        Assert.True(status.IsPremium);
        Assert.Null(status.Notice); // the card goes away
        Assert.Empty(await PendingAsync(admin));
    }

    [Fact]
    public async Task A_dismissed_notice_shows_its_reason_to_the_learner_and_in_the_bot()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        var notice = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
        var admin = await factory.SignedInClientAsync(Admin);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, (await admin.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/dismiss", new DismissPaymentNoticeRequest(" "), ApiFactory.Json)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await admin.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/dismiss", new DismissPaymentNoticeRequest("Bu ism bilan o‘tkazma yo‘q"), ApiFactory.Json)).StatusCode);

        var shown = (await StatusAsync(client)).Notice!;
        Assert.Equal((PaymentNoticeStatus.Dismissed, "Bu ism bilan o‘tkazma yo‘q"), (shown.Status, shown.DismissReason));
        Assert.Contains(_telegram.Sent, m => m.ChatId == Learner && m.Text == "To‘lov topilmadi: Bu ism bilan o‘tkazma yo‘q. Qayta yuborishingiz yoki Telegramda yozishingiz mumkin.");
        Assert.Equal(HttpStatusCode.Conflict, (await admin.PostAsJsonAsync($"/api/admin/payment-notices/{notice.Id}/confirm", new ConfirmPaymentNoticeRequest(29000, null), ApiFactory.Json)).StatusCode);

        // Sending again makes a new pending notice in its place.
        var again = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
        Assert.NotEqual(notice.Id, again.Id);
        Assert.Equal(PaymentNoticeStatus.Pending, (await StatusAsync(client)).Notice!.Status);
    }

    [Fact]
    public async Task The_learner_can_cancel_a_pending_notice()
    {
        await using var factory = NewFactory();
        var client = await factory.SignedInClientAsync(Learner);
        await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/premium/notice")).StatusCode);
        Assert.Null((await StatusAsync(client)).Notice);
        Assert.Empty(await PendingAsync(await factory.SignedInClientAsync(Admin)));
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync("/api/premium/notice")).StatusCode);
    }

    [Fact]
    public async Task Without_a_chat_set_the_owner_gets_no_message_and_the_notice_is_kept()
    {
        await using var factory = NewFactory(notify: false);
        var client = await factory.SignedInClientAsync(Learner);

        await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));

        Assert.Empty(_telegram.Sent);
        Assert.Single(await PendingAsync(await factory.SignedInClientAsync(Admin)));
    }

    [Fact]
    public async Task The_day_is_the_learners_own_and_the_notice_goes_with_the_account()
    {
        await using var factory = NewFactory();
        // 22:30 on Friday in Tashkent is already Saturday 02:30 in Seoul.
        factory.Time.SetUtcNow(new DateTimeOffset(2026, 12, 4, 17, 30, 0, TimeSpan.Zero));
        var client = await factory.SignedInClientAsync(Learner);
        await using (var setup = factory.Services.CreateAsyncScope())
        {
            var db = setup.ServiceProvider.GetRequiredService<AppDbContext>();
            var learner = await db.Users.SingleAsync(u => db.UserLogins.Any(l => l.UserId == u.Id && l.ProviderUserId == Learner.ToString()));
            learner.TimeZone = "Asia/Tashkent";
            await db.SaveChangesAsync();
        }

        var today = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice()));
        Assert.Equal(new DateOnly(2026, 12, 4), today.PaidOn);
        var yesterday = await OkAsync<PaymentNoticeDto>(await SendAsync(client, Notice(yesterday: true)));
        Assert.Equal(new DateOnly(2026, 12, 3), yesterday.PaidOn);

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync("/api/me")).StatusCode);
        await using var scope = factory.Services.CreateAsyncScope();
        Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<AppDbContext>().PaymentNotices.CountAsync());
    }
}
