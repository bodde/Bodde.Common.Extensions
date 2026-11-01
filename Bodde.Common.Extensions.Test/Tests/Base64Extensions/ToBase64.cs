using Bodde.Common.Extensions;

namespace Base64Extensions;


public class ToBase64
{
    [Fact]
    public void Null_Throws_ArgumentNullException()
    {
        string? sut = null;

#pragma warning disable CS8604 // Possible null reference argument.
        Assert.Throws<ArgumentNullException>(() => sut.ToBase64());
#pragma warning restore CS8604 // Possible null reference argument.
    }

    [Theory]
    [InlineData("", "")]
    [InlineData(" ", "IA==")]
    [InlineData("Hello World", "SGVsbG8gV29ybGQ=")]
    [InlineData("Hello World!", "SGVsbG8gV29ybGQh")]
    [InlineData("Hello World! 123", "SGVsbG8gV29ybGQhIDEyMw==")]
    [InlineData("Hello World! 123 @#$%^&*()_+", "SGVsbG8gV29ybGQhIDEyMyBAIyQlXiYqKClfKw==")]
    public void ValidInputs_ReturnBase64String(string sut, string expected)
    {
        var actual = sut.ToBase64();

        Assert.Equal(expected, actual);
    }
}
