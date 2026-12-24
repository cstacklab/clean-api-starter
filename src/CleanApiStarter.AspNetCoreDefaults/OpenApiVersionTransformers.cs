using System.Globalization;
using System.Text.Json.Nodes;

using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CleanApiStarter.AspNetCoreDefaults;

internal static class OpenApiVersionTransformers
{
    public static OpenApiOptions DescribeApiVersion(this OpenApiOptions options, int majorVersion, string headerName)
    {
        string version = majorVersion.ToString(CultureInfo.InvariantCulture);

        options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Version = version;

            return Task.CompletedTask;
        });

        options.AddOperationTransformer((operation, _, _) =>
        {
            foreach (OpenApiParameter parameter in operation.Parameters?.OfType<OpenApiParameter>() ?? [])
            {
                if (parameter.In != ParameterLocation.Header || parameter.Name != headerName)
                {
                    continue;
                }

                parameter.Description = "The requested API version";

                if (parameter.Schema is OpenApiSchema schema)
                {
                    schema.Enum = [JsonValue.Create(version)];
                }
            }

            return Task.CompletedTask;
        });

        return options;
    }
}
