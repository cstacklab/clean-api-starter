namespace CleanApiStarter.AspNetCoreDefaults;

public static class WebApplicationExtensions
{
    public static WebApplication MapEndpoints(this WebApplication app, Assembly assembly)
    {
        foreach (Type type in EndpointGroups.FindTypes(assembly))
        {
            ApiVersion apiVersion = new(EndpointGroups.GetMajorVersion(type));
            string groupName = type.Name;
            string routePrefix = type.GetProperty(nameof(IEndpointGroup.RoutePrefix))?.GetValue(null) as string
                ?? $"/api/{groupName}";
            ApiVersionSet versionSet = app.NewApiVersionSet()
                .HasApiVersion(apiVersion)
                .ReportApiVersions()
                .Build();

            RouteGroupBuilder group = app.MapGroup(routePrefix)
                .WithTags(groupName)
                .WithApiVersionSet(versionSet)
                .MapToApiVersion(apiVersion)
                .AddEndpointFilter<ValidationFilter>();

            type.GetMethod(nameof(IEndpointGroup.Map))!.Invoke(null, [group]);
        }

        return app;
    }
}
