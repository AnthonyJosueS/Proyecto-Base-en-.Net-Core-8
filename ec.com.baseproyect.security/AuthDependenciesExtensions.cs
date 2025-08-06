using ec.com.baseproyect.auth.Interfaces.Services;
using ec.com.baseproyect.auth.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ec.com.baseproyect.auth
{
    public static class AuthDependenciesExtensions
    {
        public static void AddAuthDependencies(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddScoped<ILoginServices, LoginServices>();
        }
    }
}