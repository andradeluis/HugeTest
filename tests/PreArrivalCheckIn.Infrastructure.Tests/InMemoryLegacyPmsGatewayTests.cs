using PreArrivalCheckIn.Infrastructure.LegacyPms;
using Xunit;

namespace PreArrivalCheckIn.Infrastructure.Tests;

public class InMemoryLegacyPmsGatewayTests
{
    [Fact]
    public async Task FindAsync_returns_seeded_reservation()
    {
        var snapshot = await new InMemoryLegacyPmsGateway().FindAsync("ABC123", CancellationToken.None);

        Assert.NotNull(snapshot);
        Assert.Equal("ABC123", snapshot!.FolioId);
    }

    [Fact]
    public async Task FindAsync_returns_null_for_unknown_folio()
    {
        var snapshot = await new InMemoryLegacyPmsGateway().FindAsync("NOPE99", CancellationToken.None);

        Assert.Null(snapshot);
    }

    [Fact]
    public async Task Gateway_seeds_one_reservation_per_state()
    {
        var gateway = new InMemoryLegacyPmsGateway();

        var pending = await gateway.FindAsync("DEF456", CancellationToken.None);
        var ready = await gateway.FindAsync("GHI789", CancellationToken.None);

        Assert.False(pending!.PreArrivalFlags.ProfileComplete);
        Assert.True(ready!.PreArrivalFlags.ReadyForArrival);
    }

    [Fact]
    public async Task SaveAsync_overwrites_the_stored_snapshot()
    {
        var gateway = new InMemoryLegacyPmsGateway();
        var original = await gateway.FindAsync("ABC123", CancellationToken.None);

        await gateway.SaveAsync(original! with { MarketingConsent = true }, CancellationToken.None);

        var reloaded = await gateway.FindAsync("ABC123", CancellationToken.None);
        Assert.True(reloaded!.MarketingConsent);
    }
}
