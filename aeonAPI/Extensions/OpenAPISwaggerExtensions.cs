using Microsoft.OpenApi;

namespace aeonAPI.Extensions
{
    public static class OpenAPISwaggerExtensions
    {
        public static IServiceCollection AddCustomSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Aeon Registry API",
                    Version = "v1",
                    Description = """
                    <img src="/images/aeon.png" height="120" />
                    ## Aeon Research Division

                    Internal API for managing recovered artifacts and research data.
                    """
                });

                var bearerScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid JWT token"
                };

c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
{
    Name = "Authorization",
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Description = "Enter 'Bearer' [space] and then your valid JWT token"
});

c.AddSecurityRequirement(doc =>
{
    var schemeRef = new OpenApiSecuritySchemeReference(
        referenceId: "Bearer",
        hostDocument: doc
            );

    return new OpenApiSecurityRequirement
    {
        [schemeRef] = new List<string>()
    };
});



            });

            return services;
        }
    }
}
