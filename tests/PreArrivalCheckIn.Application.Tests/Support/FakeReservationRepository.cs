using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Application.Tests.Support;

internal sealed class FakeReservationRepository : IReservationRepository
{
    private readonly Dictionary<string, Reservation> store;

    public FakeReservationRepository(params Reservation[] seed)
    {
        store = seed.ToDictionary(r => r.ReservationCode, StringComparer.OrdinalIgnoreCase);
    }

    public Reservation? Saved { get; private set; }

    public Task<Reservation?> GetByCodeAsync(
        string reservationCode,
        CancellationToken cancellationToken)
    {
        return Task.FromResult(store.GetValueOrDefault(reservationCode));
    }

    public Task SaveAsync(
        Reservation reservation,
        CancellationToken cancellationToken)
    {
        store[reservation.ReservationCode] = reservation;
        Saved = reservation;
        return Task.CompletedTask;
    }
}
