namespace CleanApiStarter.AspNetCoreDefaults;

public static partial class AspNetCoreDefaultsExtensions
{
    public static WebApplicationBuilder AddAspNetCoreDefaults(
        this WebApplicationBuilder builder,
        Assembly endpointsAssembly)
    {
        builder.Host.UseDefaultServiceProvider((_, options) =>
        {
            options.ValidateOnBuild = true;
            options.ValidateScopes = true;
        });

        builder.ConfigureOpenTelemetry();
        builder.AddSecurityDefaults();
        builder.AddProblemDetailsDefaults();
        builder.AddApiVersioningDefaults();
        builder.AddOpenApiDefaults(endpointsAssembly);
        builder.AddAuthenticationDefaults();
        builder.AddResponseCompressionDefaults();
        builder.AddHttpLoggingDefaults();
        builder.AddServiceDiscoveryDefaults();
        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

    public static WebApplication UseAspNetCoreDefaults(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseMiddleware<RequestIdMiddleware>();
        app.UseExceptionHandler();
        app.UseResponseCompression();
        app.UseAuthentication();
        app.UseHttpLogging();
        app.UseAuthorization();

        return app;
    }

    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        app.MapGet("/version", () =>
            {
                Assembly assembly = Assembly.GetEntryAssembly() ?? typeof(AspNetCoreDefaultsExtensions).Assembly;
                AssemblyInformationalVersionAttribute? informationalVersion = assembly
                    .GetCustomAttribute<AssemblyInformationalVersionAttribute>();

                return Results.Ok(new
                {
                    Application = app.Environment.ApplicationName,
                    Version = assembly.GetName().Version?.ToString(),
                    informationalVersion?.InformationalVersion
                });
            })
            .WithName("GetVersion")
            .WithTags("Version")
            .AllowAnonymous();

        app.MapHealthChecks("/health")
            .AllowAnonymous();

        app.MapHealthChecks("/alive", new HealthCheckOptions
        {
            Predicate = registration => registration.Tags.Contains("live")
        })
            .AllowAnonymous();

        return app;
    }
}
