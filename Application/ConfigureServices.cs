using Application.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application;

public static class ConfigureServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions();
        services.Configure<AISettings>(configuration.GetSection("AI"));
        services.Configure<ZammadSettings>(configuration.GetSection("Zammad"));
        services.AddAutoMapper(Assembly.GetExecutingAssembly());
        return services;
    }
}
