using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Domain.Exceptions;
using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Infrastructure.LegacyPms;

internal sealed class LegacyPmsReservationRepository(ILegacyPmsGateway gateway) : IReservationRepository
{
    public async Task<Reservation?> GetByCodeAsync(string reservationCode, CancellationToken cancellationToken)
    {
        var snapshot = await gateway.FindAsync(reservationCode, cancellationToken);
        return snapshot is null ? null : LegacyPmsMapper.ToDomain(snapshot);
    }

    public async Task SaveAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        var original = await gateway.FindAsync(reservation.ReservationCode, cancellationToken)
            ?? throw new NotFoundException(
                $"No reservation was found for code '{reservation.ReservationCode}'.");

        var updated = LegacyPmsMapper.ToSnapshot(reservation, original);
        await gateway.SaveAsync(updated, cancellationToken);
    }
}
