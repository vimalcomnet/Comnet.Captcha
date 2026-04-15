# Changelog

All notable changes to **ComnetCaptcha** are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [1.0.0] — 2026-04-15

### Added
- Initial release
- `CaptchaGenerator.Generate()` — produces a PNG CAPTCHA image
- `CaptchaGenerator.Validate()` — validates user input against stored code
- `CaptchaResult` — result object with `ToBase64Image()` and `ToDataUri()` helpers
- `CaptchaOptions` — full configuration: image size, code length, character set, noise, ripple
- `AddCaptcha()` — ASP.NET Core DI extension method
- Embedded TTF font — works without system fonts on Linux/Docker
- `SkiaSharp.NativeAssets.Linux.NoDependencies` included — no extra Dockerfile steps
- Ripple/wave distortion effect
- Randomised noise lines
- MIT licence