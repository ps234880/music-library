
using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Repositories;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Repository registrations
        // Tells DI which repository implementation to use when a service requests an interface.
        services.AddScoped<ISongRepository, SongRepository>();
        services.AddScoped<IArtistRepository, ArtistRepository>();

        // Service registrations
        // Registers application services so DI can create them and inject their dependencies.
        services.AddScoped<SongService>();
        services.AddScoped<ArtistService>();

        return services;
    }
}
