using AspNetExample.Service;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetExample.Shared;

public static class ServiceExtension
{
    public static void RegisterSharedServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<IGuidProvider, GuidProvider>();
        serviceCollection.AddSingleton<IDateTimeProvider, DateTimeProvider>();
    }
}