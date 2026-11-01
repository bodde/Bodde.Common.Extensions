using Bodde.Common.Extensions;
using Bodde.Common.Extensions.Test.Models;

namespace Base64Extensions;

public class FromBase64
{
    [Fact]
    public void Null_Throws_ArgumentNullException()
    {
        string? sut = null;

#pragma warning disable CS8604 // Possible null reference argument.
        Assert.Throws<ArgumentNullException>(() => sut.FromBase64());
#pragma warning restore CS8604 // Possible null reference argument.
    }

    [Theory]
    [InlineData("InvalidBase64String")]
    [InlineData("SGVsbG8gV29ybGQhIDEyMw==SGVsbG8gV29ybGQhIDEyMw==")]
    public void InvalidBase64String_Throws_FormatException(string sut)
    {
        Assert.Throws<FormatException>(() => sut.FromBase64());
    }
    
    [Theory]
    [InlineData("", "")]
    [InlineData("IA==", " ")]
    [InlineData("SGVsbG8gV29ybGQ=", "Hello World")]
    [InlineData("SGVsbG8gV29ybGQh", "Hello World!")]
    [InlineData("SGVsbG8gV29ybGQhIDEyMw==", "Hello World! 123")]
    [InlineData("SGVsbG8gV29ybGQhIDEyMyBAIyQlXiYqKClfKw==", "Hello World! 123 @#$%^&*()_+")]
    public void ValidBase64String_ReturnsDecodedString(string sut, string expected)
    {
        var actual = sut.FromBase64();

        Assert.Equal(expected, actual);
    }
}
