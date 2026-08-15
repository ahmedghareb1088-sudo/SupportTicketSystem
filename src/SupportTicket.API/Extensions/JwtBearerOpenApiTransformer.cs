using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace SupportTicket.API.Extensions;

public sealed class JwtBearerOpenApiTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        foreach (var group in context.DescriptionGroups)
        {
            foreach (var description in group.Items)
            {
                var endpointMetadata =
                    description.ActionDescriptor.EndpointMetadata;

                var requiresAuthorization =
                    endpointMetadata.OfType<IAuthorizeData>().Any();

                var allowsAnonymous =
                    endpointMetadata.OfType<IAllowAnonymous>().Any();

                if (!requiresAuthorization || allowsAnonymous)
                {
                    continue;
                }

                var path = description.RelativePath;

                if (string.IsNullOrWhiteSpace(path))
                {
                    continue;
                }

                if (!document.Paths.TryGetValue(
                        "/" + path.TrimStart('/'),
                        out var openApiPath))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(description.HttpMethod))
                {
                    continue;
                }

                if (!Enum.TryParse<OperationType>(
                        description.HttpMethod,
                        true,
                        out var operationType))
                {
                    continue;
                }

                if (!openApiPath.Operations.TryGetValue(
                        operationType,
                        out var operation))
                {
                    continue;
                }

                operation.Security ??= [];

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = "Bearer",
                                    Type = ReferenceType.SecurityScheme
                                }
                            }
                        ] = Array.Empty<string>()
                    });
            }
        }

        return Task.CompletedTask;
    }
}