# ComnetSolution.Captcha

[![NuGet](https://img.shields.io/nuget/v/ComnetSolution.Captcha.svg)](https://www.nuget.org/packages/ComnetSolution.Captcha)
[![NuGet Downloads](https://img.shields.io/nuget/dt/ComnetSolution.Captcha.svg)](https://www.nuget.org/packages/ComnetSolution.Captcha)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com)

A lightweight, **cross-platform CAPTCHA image generator** for .NET built on [SkiaSharp](https://github.com/mono/SkiaSharp).  
Works on **Linux Docker** and **Windows** without any system font installation — the font is embedded in the package.

---

## Features

- ✅ Cross-platform: Linux, Windows, macOS, Docker
- ✅ Embedded font — no system fonts required
- ✅ Ripple/wave distortion effect
- ✅ Randomised noise lines
- ✅ Fully configurable character set, image size, and code length
- ✅ Built-in `Validate()` helper (case-insensitive by default)
- ✅ ASP.NET Core DI extension (`AddCaptcha`)
- ✅ Returns Base64 / data URI helpers on the result object
- ✅ Targets .NET 10

---

## Installation

```bash
dotnet add package ComnetSolution.Captcha
```

Or via the NuGet Package Manager:

```
Install-Package ComnetSolution.Captcha
```

---

## Quick Start

### Minimal (no DI)

```csharp
using ComnetCaptcha;

// Generate with defaults (120×36 px, 4 chars)
CaptchaResult result = CaptchaGenerator.Generate();

// Send the PNG bytes to the client
return File(result.CaptchaByteData, "image/png");
```

### In HTML as a data URI

```csharp
CaptchaResult result = CaptchaGenerator.Generate();
string imgSrc = result.ToDataUri(); // "data:image/png;base64,..."
```

```html
<img src="@imgSrc" alt="CAPTCHA" />
```

### Validate user input

```csharp
string stored = HttpContext.Session.GetString("captcha") ?? "";
string input  = Request.Form["captcha"];

bool valid = CaptchaGenerator.Validate(captchaToken, input); // case-insensitive
```

---

## ASP.NET Core Integration

### Program.cs / Startup

```csharp
builder.Services.AddCaptcha(options =>
{
    options.Width         = 160;
    options.Height        = 48;
    options.CodeLength    = 6;
    options.NoiseLineCount = 3;
    options.RippleWave    = 4;
    options.Letters       = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
    options.ValidityMinutes = 5;
    options.EncryptionIV = "ComnetCaptchaEncryptionIV";
    options.EncryptionKey = "ComnetCaptchaEncryptionKey";
    options.CaseSensitive  = false;
});
```

### Controller

```csharp
[ApiController]
[Route("api/[controller]")]
public class CaptchaController : ControllerBase
{
    private readonly CaptchaOptions _options;

    public CaptchaController(CaptchaOptions options)
        => _options = options;

    [HttpGet("image")]
    public IActionResult GetImage()
    {
        var result = CaptchaGenerator.Generate(_options);
        HttpContext.Session.SetString("captcha_code", result.CaptchaCode);
        return File(result.CaptchaByteData, "image/png");
    }

    [HttpPost("verify")]
    public IActionResult Verify([FromForm] string userInput)
    {
        var stored = HttpContext.Session.GetString("captcha_code") ?? "";
        return Ok(new { valid = CaptchaGenerator.Validate(stored, userInput) });
    }
}
```

### Minimal API (here no session, so handle via token, pass token and image data to client, then validate with token on submit)

```csharp
app.MapGet("/captcha", (CaptchaOptions opts, ISession session) =>
{
    var result = CaptchaGenerator.Generate(opts);
    return new {Img=result.ToDataUri(), Token=result.CaptchaToken};
});
For validate:
app.MapPost("/captcha/verify", (string token, string userInput) =>
{
    return new { valid = CaptchaGenerator.Validate(token, userInput) };
});
```

---

## Configuration Reference

All options can be set via `CaptchaOptions`:

| Property | Type | Default | Description |
|---|---|---|---|
| `Letters` | `string` | `"ABCDEFGHJKMNPQRSTUVWXYZ23456789"` | Character pool (ambiguous chars excluded) |
| `CodeLength` | `int` | `4` | Number of characters in the code |
| `Width` | `int` | `120` | Image width in pixels |
| `Height` | `int` | `36` | Image height in pixels |
| `NoiseLineCount` | `int` | `2` | Number of random noise lines |
| `RippleWave` | `short` | `3` | Wave distortion intensity (0 = disabled) |
| `CaseSensitive` | `bool` | `false` | Whether `Validate()` is case-sensitive |
| `ValidityMinutes` | `int` | `5` | Recommended expiry time for generated codes |
| `EncryptionKey` | `string` | `null` | Optional key for encrypting |
| `EncryptionIV` | `string` | `null` | Optional IV for encrypting |


---

## CaptchaResult Properties

| Member | Type | Description |
|---|---|---|
| `CaptchaCode` | `string` | The plaintext code to store server-side |
| `CaptchaByteData` | `byte[]` | Raw PNG image bytes |
| `Timestamp` | `DateTime` | UTC time of generation (for expiry logic) |
| `ToBase64Image()` | `string` | Base64-encoded PNG string |
| `ToDataUri()` | `string` | `data:image/png;base64,...` URI |
| `CaptchaToken` | `string` | Encrypted token containing code and timestamp (if encryption options set) |

---

## Font Note

The package ships with an **embedded TTF font** so it works out-of-the-box on Linux Docker containers where Arial (or other common fonts) may not be installed.

If you build from source, place a `.ttf` file at:

```
src/ComnetCaptcha/Fonts/Arial.ttf
```

For redistribution-safe font alternatives consider:
- [Liberation Sans](https://github.com/liberationfonts/liberation-fonts) (Apache 2.0 — metrically compatible with Arial)
- [Noto Sans](https://fonts.google.com/noto/specimen/Noto+Sans) (OFL)

---

## Docker / Linux

No extra steps needed. The NuGet package includes `SkiaSharp.NativeAssets.Linux.NoDependencies`, so you don't need to install libfontconfig or other native libraries in your Dockerfile.

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "YourApp.dll"]
```

---

## Building & Running Tests

```bash
git clone https://github.com/yourusername/ComnetCaptcha
cd ComnetCaptcha

# Place a TTF font at:
# src/ComnetCaptcha/Fonts/Arial.ttf

dotnet build
dotnet test
```

---

## License

[MIT](LICENSE) © 2026 Comnet Solutions Pte. Lte.