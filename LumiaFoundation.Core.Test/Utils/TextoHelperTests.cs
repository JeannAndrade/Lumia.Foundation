using LumiaFoundation.Core.Utils;

namespace LumiaFoundation.Core.Test.Utils;

public class TextoHelperTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    public void ExtrairHashtags_WhenTextIsNullOrWhiteSpace_ReturnsEmptyTextAndTags(string? texto)
    {
        // Act
        var result = TextoHelper.ExtrairHashtags(texto!, out var tags);

        // Assert
        Assert.Equal(string.Empty, result);
        Assert.Empty(tags);
    }

    [Fact]
    public void ExtrairHashtags_WhenTextContainsHashtags_RemovesThemAndReturnsTagsInOrder()
    {
        // Arrange
        const string texto = "Pintura do quarto #Pendente #Atrasado";

        // Act
        var result = TextoHelper.ExtrairHashtags(texto, out var tags);

        // Assert
        Assert.Equal("Pintura do quarto", result);
        Assert.Equal(["Pendente", "Atrasado"], tags);
    }

    [Fact]
    public void ExtrairHashtags_WhenTextHasRepeatedTags_PreservesTagOrderAndDuplicates()
    {
        // Arrange
        const string texto = "  #Casa   texto #dia-1 #Casa ";

        // Act
        var result = TextoHelper.ExtrairHashtags(texto, out var tags);

        // Assert
        Assert.Equal("texto", result);
        Assert.Equal(["Casa", "dia-1", "Casa"], tags);
    }

    [Fact]
    public void ExtrairHashtags_WhenTokenIsOnlyHash_KeepsItInText()
    {
        // Arrange
        const string texto = "Texto # simples";

        // Act
        var result = TextoHelper.ExtrairHashtags(texto, out var tags);

        // Assert
        Assert.Equal("Texto # simples", result);
        Assert.Empty(tags);
    }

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
