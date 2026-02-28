using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace UrbanBase.API.Filters
{
    public class AuthorizeCheckOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasAuthorizeAttribute =
                context.MethodInfo.DeclaringType?.GetCustomAttribute<AuthorizeAttribute>(inherit: true) != null ||
                context.MethodInfo.GetCustomAttribute<AuthorizeAttribute>(inherit: true) != null;

            if (!hasAuthorizeAttribute)
                return;

            operation.Security ??= new List<OpenApiSecurityRequirement>();

            var securityScheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [securityScheme] = Array.Empty<string>()
            });
        }
    }
}
