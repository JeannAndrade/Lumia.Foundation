using LumiaFoundation.Core.Utils;

namespace LumiaFoundation.Core.Test.Utils;

public class TextoHelperTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    public void Normalizar_WhenTextIsNullOrWhiteSpace_ReturnsEmptyString(string? texto)
    {
        // Act
        var result = TextoHelper.Normalizar(texto!);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Theory]
    [InlineData("Ótimo", "OTIMO")]
    [InlineData("Computação", "COMPUTACAO")]
    [InlineData("AÇÃO, coração!", "ACAO, CORACAO!")]
    [InlineData("cafe\u0301", "CAFE")]
    public void Normalizar_WhenTextContainsAccents_RemovesDiacriticsAndUppercases(
        string texto,
        string expected)
    {
        // Act
        var result = TextoHelper.Normalizar(texto);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Normalizar_WhenTextHasNoAccents_PreservesCharactersAndWhitespace()
    {
        // Arrange
        const string texto = "Hello, world! 123";

        // Act
        var result = TextoHelper.Normalizar(texto);

        // Assert
        Assert.Equal("HELLO, WORLD! 123", result);
    }
}
