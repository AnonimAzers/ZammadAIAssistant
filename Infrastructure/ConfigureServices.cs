using Application.Interfaces;
using Application.Models;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure;

public static class ConfigureServices
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient<IZammadAPIService, ZammadApiService>((provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<ZammadSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });

        services.AddHttpClient<IAssistantService, AssistantService>((provider, client) =>
        {
            var settings = provider.GetRequiredService<IOptions<AISettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });
        return services;
    }
}
