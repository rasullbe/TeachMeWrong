using TeachMeWrong.Api.Localization;

namespace TeachMeWrong.Api.Tests;

public class RequestLocaleTests
{
    [Theory]
    [InlineData(null, "ru")]
    [InlineData("", "ru")]
    [InlineData("uz-UZ,ru;q=0.9", "uz")]
    [InlineData("EN-us,en;q=0.8", "en")]
    [InlineData("fr-FR,de;q=0.7", "ru")]
    [InlineData("ru-RU", "ru")]
    public void FromHeader_ResolvesSupportedLocale(string? header, string expected) =>
        Assert.Equal(expected, RequestLocale.FromHeader(header));
}
