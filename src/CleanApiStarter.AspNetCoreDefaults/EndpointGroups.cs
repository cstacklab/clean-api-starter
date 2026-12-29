namespace CleanApiStarter.AspNetCoreDefaults;

internal static class EndpointGroups
{
    public static IEnumerable<Type> FindTypes(Assembly assembly)
    {
        return assembly.GetExportedTypes()
            .Where(type => type is { IsAbstract: false, IsInterface: false }
                && type.IsAssignableTo(typeof(IEndpointGroup)));
    }

    public static int GetMajorVersion(Type endpointGroupType)
    {
        return endpointGroupType.GetProperty(nameof(IEndpointGroup.MajorVersion))?.GetValue(null) as int? ?? 1;
    }
}
