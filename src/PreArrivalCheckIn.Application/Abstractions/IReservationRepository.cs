using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Application.Abstractions;

public interface IReservationRepository
{
    Task<Reservation?> GetByCodeAsync(
        string reservationCode,
        CancellationToken cancellationToken);

    Task SaveAsync(
        Reservation reservation,
        CancellationToken cancellationToken);
}
