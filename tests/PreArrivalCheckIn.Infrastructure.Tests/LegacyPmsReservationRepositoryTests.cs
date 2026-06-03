using PreArrivalCheckIn.Infrastructure.LegacyPms;
using Xunit;

namespace PreArrivalCheckIn.Infrastructure.Tests;

public class LegacyPmsReservationRepositoryTests
{
    [Fact]
    public async Task GetByCodeAsync_returns_domain_reservation()
    {
        var repository = new LegacyPmsReservationRepository(
            new InMemoryLegacyPmsGateway());

        var reservation = await repository.GetByCodeAsync(
            "ABC123",
            CancellationToken.None);

        Assert.NotNull(reservation);
        Assert.Equal("ABC123", reservation!.ReservationCode);
        Assert.Equal("Ava", reservation.Guest.FirstName);
    }

    [Fact]
    public async Task GetByCodeAsync_returns_null_for_unknown_reservation()
    {
        var repository = new LegacyPmsReservationRepository(
            new InMemoryLegacyPmsGateway());

        Assert.Null(await repository.GetByCodeAsync("NOPE99", CancellationToken.None));
    }

    [Fact]
    public async Task SaveAsync_persists_domain_changes_through_the_gateway()
    {
        var repository = new LegacyPmsReservationRepository(
            new InMemoryLegacyPmsGateway());

        var reservation = await repository.GetByCodeAsync(
            "ABC123",
            CancellationToken.None);

        reservation!.MarkReadyForArrival();
        await repository.SaveAsync(reservation, CancellationToken.None);

        var reloaded = await repository.GetByCodeAsync("ABC123", CancellationToken.None);
        Assert.True(reloaded!.ReadyForArrival);
    }
}
