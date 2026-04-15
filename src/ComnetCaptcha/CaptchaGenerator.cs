using System.Reflection;
using System.Text;
using ComnetCaptcha.Models;
using ComnetCaptcha.Utility;
using SkiaSharp;

namespace ComnetCaptcha;

/// <summary>
/// Cross-platform CAPTCHA image generator powered by SkiaSharp.
/// Works on Linux and Windows without requiring system-installed fonts.
/// </summary>
public static class CaptchaGenerator
{
    private const string EmbeddedFontResourceName = "ComnetCaptcha.Fonts.Arial.ttf";

    // Lazily load the embedded font once
    private static readonly Lazy<SKTypeface> _typeface = new(LoadEmbeddedTypeface);

    /// <summary>
    /// Generates a CAPTCHA image using the provided options.
    /// </summary>
    /// <param name="options">Generation options. Pass <c>null</c> to use defaults.</param>
    /// <returns>A <see cref="CaptchaResult"/> containing the code and PNG bytes.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the embedded font resource cannot be located.
    /// </exception>
    public static CaptchaResult Generate(CaptchaOptions? options = null)
    {
        options ??= new CaptchaOptions();

        string captchaCode = GenerateCode(options);

        using SKBitmap bitmap = new(options.Width, options.Height);
        using SKCanvas canvas = new(bitmap);
        Random rand = new();

        canvas.Clear(GetRandomLightColor(rand));
        DrawText(rand, options, captchaCode, canvas);
        DrawNoiseLines(rand, options, canvas);

        if (options.RippleWave > 0)
            ApplyRipple(bitmap, options.RippleWave);

        using MemoryStream ms = new();
        using SKManagedWStream wstream = new(ms);
        bitmap.Encode(wstream, SKEncodedImageFormat.Png, 100);


        return new CaptchaResult
        {
            CaptchaCode = captchaCode,
            CaptchaByteData = ms.ToArray(),
            Timestamp = DateTime.UtcNow,
            CaptchaToken = Encryption.Encrypt(captchaCode + "|" + DateTime.UtcNow.AddMinutes(options.ValidityMinutes).ToString("yyyy-MM-dd HH:mm"), options.EncryptionKey, options.EncryptionIV),
        };
    }

    /// <summary>
    /// Validates user input against a previously generated CAPTCHA code.
    /// </summary>
    /// <param name="captchaToken">The token stored from a prior <see cref="Generate"/> call.</param>
    /// <param name="userInput">The value the user typed.</param>
    /// <param name="options">Optional CAPTCHA options.</param>
    /// <returns><c>true</c> if the input matches the code.</returns>
    public static bool Validate(string captchaToken, string userInput, CaptchaOptions? options = null)
    {
        options ??= new CaptchaOptions();
        if (string.IsNullOrWhiteSpace(captchaToken) || string.IsNullOrWhiteSpace(userInput))
            return false;

        string[] decrypt = Encryption.Decrypt(captchaToken, options.EncryptionKey, options.EncryptionIV).Split('|');

        return (options.CaseSensitive
            ? string.Equals(decrypt[0], userInput, StringComparison.Ordinal)
            : string.Equals(decrypt[0], userInput, StringComparison.OrdinalIgnoreCase)) && Convert.ToDateTime(decrypt[1]) >= DateTime.UtcNow;
    }

    // ──────────────────────────────────────────────
    // Private helpers
    // ──────────────────────────────────────────────

    private static string GenerateCode(CaptchaOptions options)
    {
        if (string.IsNullOrEmpty(options.Letters))
            throw new ArgumentException("CaptchaOptions.Letters must not be empty.", nameof(options));

        Random rand = new();
        StringBuilder sb = new(options.CodeLength);

        for (int i = 0; i < options.CodeLength; i++)
            sb.Append(options.Letters[rand.Next(options.Letters.Length)]);

        return sb.ToString();
    }

    private static void DrawText(Random rand, CaptchaOptions options, string code, SKCanvas canvas)
    {
        int fontSize = options.Width / (code.Length + 2);

        using SKFont font = new(_typeface.Value, fontSize);
        using SKPaint paint = new() { IsAntialias = true };

        float spacing = options.Width / (float)(code.Length + 1);
        float yCenter = options.Height / 2f;
        float baselineOffset = font.Metrics.CapHeight / 2f;

        for (int i = 0; i < code.Length; i++)
        {
            paint.Color = GetRandomDeepColor(rand);

            float x = (i + 1) * spacing + rand.Next(-5, 5);
            float y = yCenter + baselineOffset + rand.Next(-5, 5);

            canvas.DrawText(code[i].ToString(), x, y, SKTextAlign.Center, font, paint);
        }
    }

    private static void DrawNoiseLines(Random rand, CaptchaOptions options, SKCanvas canvas)
    {
        using SKPaint paint = new() { StrokeWidth = 2, IsAntialias = true };

        for (int i = 0; i < options.NoiseLineCount; i++)
        {
            paint.Color = GetRandomDeepColor(rand);

            canvas.DrawLine(
                rand.Next(0, options.Width),
                rand.Next(0, options.Height),
                rand.Next(0, options.Width),
                rand.Next(0, options.Height),
                paint);
        }
    }

    private static void ApplyRipple(SKBitmap bitmap, short wave)
    {
        int w = bitmap.Width;
        int h = bitmap.Height;

        // Copy source pixels
        using SKBitmap src = new(w, h);
        using (SKCanvas c = new(src)) c.DrawBitmap(bitmap, 0, 0);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                double xo = wave * Math.Sin(2.0 * Math.PI * y / 128.0);
                double yo = wave * Math.Cos(2.0 * Math.PI * x / 128.0);

                int sx = Math.Clamp((int)(x + xo), 0, w - 1);
                int sy = Math.Clamp((int)(y + yo), 0, h - 1);

                bitmap.SetPixel(x, y, src.GetPixel(sx, sy));
            }
        }
    }

    private static SKColor GetRandomLightColor(Random rand)
    {
        const int low = 180, high = 255;
        return new SKColor(
            (byte)rand.Next(low, high),
            (byte)rand.Next(low, high),
            (byte)rand.Next(low, high));
    }

    private static SKColor GetRandomDeepColor(Random rand)
    {
        return new SKColor(
            (byte)rand.Next(160),
            (byte)rand.Next(100),
            (byte)rand.Next(160));
    }

    private static SKTypeface LoadEmbeddedTypeface()
    {
        var assembly = Assembly.GetExecutingAssembly();
        using Stream? stream = assembly.GetManifestResourceStream(EmbeddedFontResourceName) ?? throw new InvalidOperationException(
                $"Embedded font '{EmbeddedFontResourceName}' not found. " +
                "Ensure the file is included as an EmbeddedResource in the project.");
        return SKTypeface.FromStream(stream);
    }
}
