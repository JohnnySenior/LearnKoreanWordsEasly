using Lugat.Application.Vocabulary;

namespace Lugat.Application.Tests.Vocabulary;

/// <summary>L-98: a "which word is right?" question must explain every wrong option.</summary>
public class UsageQuestionCheckTests
{
    private const string Sentence = "___가 지금 집에 없어요.";

    [Fact]
    public void A_question_whose_explanation_is_about_another_option_is_refused()
    {
        // The real case: 아버지 (also right) offered as wrong, the explanation only about 엄마.
        Assert.Null(UsageService.CheckQuestion("Dadam hozir uyda yo‘q.", Sentence, "아빠", ["아버지", "엄마"],
            "Gap otasi haqida bo‘lgani uchun 아빠 to‘g‘ri, 엄마 noto‘g‘ri."));
        Assert.Equal(["아버지"], UsageService.Unexplained("Gap otasi haqida bo‘lgani uchun 아빠 to‘g‘ri, 엄마 noto‘g‘ri.", ["아버지", "엄마"]));
    }

    [Fact]
    public void Naming_every_wrong_option_passes_and_a_conjugated_one_counts_by_its_stem()
    {
        Assert.NotNull(UsageService.CheckQuestion("Dadam hozir uyda yo‘q.", Sentence, "아빠", ["엄마"],
            "Gap otasi haqida: 아빠 to‘g‘ri, 엄마 — ona."));
        // 가져왔어요 is named by "가져오다": the first two syllables are enough.
        Assert.Empty(UsageService.Unexplained("Odamni olib kelganda 데려오다, narsani — 가져오다.", ["가져왔어요"]));
        Assert.Equal(["사왔어요"], UsageService.Unexplained("Odamni olib kelganda 데려오다, narsani — 가져오다.", ["가져왔어요", "사왔어요"]));
    }
}
