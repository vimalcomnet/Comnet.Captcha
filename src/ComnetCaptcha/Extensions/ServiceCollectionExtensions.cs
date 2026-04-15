using ComnetCaptcha.Models;
using Microsoft.Extensions.DependencyInjection;

namespace ComnetCaptcha.Extensions;

/// <summary>
/// Extension methods for registering ComnetCaptcha services with ASP.NET Core DI.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers CAPTCHA generation options so they can be injected via
    /// <c>IOptions&lt;CaptchaOptions&gt;</c>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configure">Optional delegate to configure <see cref="CaptchaOptions"/>.</param>
    /// <returns>The same <see cref="IServiceCollection"/> for chaining.</returns>
    public static IServiceCollection AddCaptcha(
        this IServiceCollection services,
        Action<CaptchaOptions>? configure = null)
    {
        var options = new CaptchaOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);

        return services;
    }
}
