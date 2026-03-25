using Microsoft.OpenApi.Models;
using System.Reflection;

namespace SCA.Infrastructure.ApiService.Setup
{
    /// <summary>
    /// SwaggerSetup
    /// </summary>
    public static class SwaggerSetup
    {

        /// <summary>
        /// ConfigureSwagger
        /// </summary>
        /// <param name="services"></param>
        public static void ConfigureSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(s =>
            {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                s.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

                s.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Jarvis API",
                    Description = "API for Jarvis services."
                });

            });


        }


        /// <summary>
        /// ConfigureSwagger
        /// </summary>
        /// <param name="app"></param>

        public static void ConfigureSwagger(this IApplicationBuilder app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {

#if DEBUG
                // For Debug in Kestrel
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "TRANE JARVIS API");

#else
   // To deploy on IIS
      c.SwaggerEndpoint("/swagger/v1/swagger.json", "TRANE JARVIS API");


#endif



            });


        }
    }
}
