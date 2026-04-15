using ComnetCaptcha.Models;
using Xunit;

namespace ComnetCaptcha.Tests;

public class CaptchaGeneratorTests
{
    // NOTE: These tests require the embedded Arial.ttf to be present.
    // They are integration-style tests for the rendering pipeline.

    [Fact]
    public void Validate_CorrectCode_ReturnsTrue()
    {
        const string code = "ABCD";
        Assert.True(CaptchaGenerator.Validate(code, "ABCD"));
    }

    [Fact]
    public void Validate_CaseInsensitive_ReturnsTrue()
    {
        Assert.True(CaptchaGenerator.Validate("ABCD", "abcd"));
    }

    [Fact]
    public void Validate_CaseSensitive_ReturnsFalse()
    {
        Assert.False(CaptchaGenerator.Validate("ABCD", "abcd"));
    }

    [Fact]
    public void Validate_WrongCode_ReturnsFalse()
    {
        Assert.False(CaptchaGenerator.Validate("ABCD", "WXYZ"));
    }

    [Fact]
    public void Validate_EmptyInput_ReturnsFalse()
    {
        Assert.False(CaptchaGenerator.Validate("ABCD", ""));
    }

    [Fact]
    public void Validate_EmptyCode_ReturnsFalse()
    {
        Assert.False(CaptchaGenerator.Validate("", "ABCD"));
    }

    [Fact]
    public void GeneratedCode_HasCorrectLength()
    {
        var options = new CaptchaOptions { CodeLength = 6 };
        // Access via reflection to test private method — or use Generate() result
        var result = CaptchaGenerator.Generate(options);
        Assert.Equal(6, result.CaptchaCode.Length);
    }

    [Fact]
    public void GeneratedCode_OnlyContainsLetterPoolCharacters()
    {
        var options = new CaptchaOptions { Letters = "ABC" };
        var result = CaptchaGenerator.Generate(options);
        Assert.All(result.CaptchaCode, c => Assert.Contains(c, options.Letters));
    }

    [Fact]
    public void Generate_ProducesNonEmptyPngBytes()
    {
        var result = CaptchaGenerator.Generate();
        Assert.NotEmpty(result.CaptchaByteData);
        // PNG magic bytes: 137 80 78 71 13 10 26 10
        Assert.Equal(0x89, result.CaptchaByteData[0]);
        Assert.Equal(0x50, result.CaptchaByteData[1]); // 'P'
        Assert.Equal(0x4E, result.CaptchaByteData[2]); // 'N'
        Assert.Equal(0x47, result.CaptchaByteData[3]); // 'G'
    }

    [Fact]
    public void ToBase64Image_ReturnsValidBase64()
    {
        var result = CaptchaGenerator.Generate();
        var base64 = result.ToBase64Image();
        Assert.NotEmpty(base64);
        // Should not throw
        Convert.FromBase64String(base64);
    }

    [Fact]
    public void ToDataUri_StartsWithCorrectPrefix()
    {
        var result = CaptchaGenerator.Generate();
        Assert.StartsWith("data:image/png;base64,", result.ToDataUri());
    }

    [Fact]
    public void Generate_Timestamp_IsUtc()
    {
        var result = CaptchaGenerator.Generate();
        Assert.Equal(DateTimeKind.Utc, result.Timestamp.Kind);
    }
}
