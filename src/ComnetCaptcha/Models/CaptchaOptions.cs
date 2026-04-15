namespace ComnetCaptcha.Models;

/// <summary>
/// Configuration options for CAPTCHA generation.
/// </summary>
public sealed class CaptchaOptions
{
    /// <summary>
    /// The pool of characters used to generate CAPTCHA codes.
    /// Defaults to uppercase letters and digits, excluding visually
    /// ambiguous characters (0, O, I, 1, l).
    /// </summary>
    public string Letters { get; set; } = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    /// <summary>
    /// Number of characters in the CAPTCHA code. Defaults to 4.
    /// </summary>
    public int CodeLength { get; set; } = 4;

    /// <summary>
    /// Width of the generated CAPTCHA image in pixels. Defaults to 120.
    /// </summary>
    public int Width { get; set; } = 120;

    /// <summary>
    /// Height of the generated CAPTCHA image in pixels. Defaults to 36.
    /// </summary>
    public int Height { get; set; } = 36;

    /// <summary>
    /// Number of random noise lines drawn across the image. Defaults to 2.
    /// Higher values increase difficulty.
    /// </summary>
    public int NoiseLineCount { get; set; } = 2;

    /// <summary>
    /// Intensity of the ripple/wave distortion effect.
    /// Set to 0 to disable. Defaults to 3.
    /// </summary>
    public short RippleWave { get; set; } = 3;

    /// <summary>
    /// Whether the CAPTCHA validation is case-sensitive.
    /// Defaults to false (case-insensitive).
    /// </summary>
    public bool CaseSensitive { get; set; } = false;

    /// <summary>
    /// The validity period of the CAPTCHA in minutes. Defaults to 5.
    /// </summary>
    public int ValidityMinutes { get; set; } = 5;
    /// <summary>
    /// The IV of Encryption for the CAPTCHA. Defaults to "ComnetCaptchaEncryptionIV".
    /// </summary>
    public string EncryptionIV { get; set; } = "ComnetCaptchaEncryptionIV";
    /// <summary>
    /// The key of Encryption for the CAPTCHA. Defaults to "ComnetCaptchaEncryptionKey".
    /// </summary>
    public string EncryptionKey { get; set; } = "ComnetCaptchaEncryptionKey";
}
