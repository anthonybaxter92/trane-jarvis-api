using JARVIS.Shared.Config;
using JARVIS.Application.UseCases;
using JARVIS.Application.Configuration;
using JARVIS.Infrastructure.LDAP.Interfaces;
using JARVIS.Infrastructure.LDAP.Services;
using JARVIS.Infrastructure.LDAP.Config;

namespace JARVIS.Infrastructure.ApiService.Setup
{
	/// <summary>
	/// ParamsSetup
	/// </summary>
	public static class ParamsSetup
    {
        /// <summary>
        /// ConfigureParams
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public static void ConfigureParams(this IServiceCollection services, IConfiguration configuration)
        {


            //Configure application params
            ConfigParams configParams = new ConfigParams();

            //#if DEBUG
            configParams = configuration.GetSection("Config-Params").Get<ConfigParams>() ?? new();
            configParams.DB_ConnectionString = configuration.GetConnectionString("DatabaseConnectionString") ?? string.Empty;

            //#else
            //            configParams.DB_ConnectionString = Environment.GetEnvironmentVariable("DatabaseConnectionString");

            //#endif


            var ldapSettings = configuration.GetSection("LdapSettings").Get<LdapSettings>();
            services.AddSingleton(ldapSettings!);
            services.AddScoped<ILdapService, LdapService>();
            services.AddScoped<ILdapAuthenticationService, LdapAuthenticationService>();


            services.AddSingleton<AppTokens>();
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            services.AddSingleton<ConfigParams>(configParams);
          



        }
    }
}
