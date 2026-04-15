namespace ComnetCaptcha.Models;

/// <summary>
/// Represents the result of a generated CAPTCHA image.
/// </summary>
public sealed class CaptchaResult
{
    /// <summary>
    /// The plain-text CAPTCHA code that the user must match.
    /// Store this (e.g. in session/cache) to validate user input.
    /// </summary>
    public string CaptchaCode { get; init; } = string.Empty;

    /// <summary>
    /// Raw PNG image bytes. Return these to the client as
    /// <c>image/png</c> or convert to a Base64 data URI.
    /// </summary>
    public byte[] CaptchaByteData { get; init; } = [];

    /// <summary>
    /// UTC timestamp of when the CAPTCHA was generated.
    /// Use this to implement expiry logic.
    /// </summary>
    public DateTime Timestamp { get; init; }

    /// <summary>
    /// Returns the image as a Base64-encoded string suitable for use
    /// in an HTML <c>&lt;img src="data:image/png;base64,..."&gt;</c> tag.
    /// </summary>
    public string ToBase64Image() => Convert.ToBase64String(CaptchaByteData);

    /// <summary>
    /// Returns the full data URI for the PNG image.
    /// </summary>
    public string ToDataUri() => $"data:image/png;base64,{ToBase64Image()}";
    /// <summary>
    /// Returns the encrypted token for the CAPTCHA, which can be used for validation.
    /// </summary>
    public string CaptchaToken { get; set; } = string.Empty;
}
