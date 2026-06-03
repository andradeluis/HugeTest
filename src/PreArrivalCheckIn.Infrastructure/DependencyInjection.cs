using Microsoft.Extensions.DependencyInjection;
using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Infrastructure.LegacyPms;

namespace PreArrivalCheckIn.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ILegacyPmsGateway, InMemoryLegacyPmsGateway>();
        services.AddScoped<IReservationRepository, LegacyPmsReservationRepository>();
        return services;
    }
}
