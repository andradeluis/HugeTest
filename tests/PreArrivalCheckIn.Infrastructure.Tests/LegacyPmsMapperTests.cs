using PreArrivalCheckIn.Domain.Reservations;
using PreArrivalCheckIn.Infrastructure.LegacyPms;
using Xunit;

namespace PreArrivalCheckIn.Infrastructure.Tests;

public class LegacyPmsMapperTests
{
    [Fact]
    public void ToDomain_maps_legacy_snapshot_to_reservation()
    {
        var reservation = LegacyPmsMapper.ToDomain(SampleSnapshot());

        Assert.Equal("ABC123", reservation.ReservationCode);
        Assert.Equal("Ava", reservation.Guest.FirstName);
        Assert.True(reservation.ContactPreferences.PreferEmail);
        Assert.Single(reservation.TravelDocuments);
        Assert.Equal(CheckInState.ProfileComplete, reservation.State);
    }

    [Fact]
    public void ToSnapshot_preserves_legacy_only_fields()
    {
        var original = SampleSnapshot();

        var snapshot = LegacyPmsMapper.ToSnapshot(LegacyPmsMapper.ToDomain(original), original);

        Assert.Equal(original.FolioId, snapshot.FolioId);
        Assert.Equal(original.AuthorizationVoucher, snapshot.AuthorizationVoucher);
    }

    [Fact]
    public void ToSnapshot_recomputes_flags_from_the_domain()
    {
        var original = SampleSnapshot();
        var reservation = LegacyPmsMapper.ToDomain(original);
        reservation.MarkReadyForArrival();

        var snapshot = LegacyPmsMapper.ToSnapshot(reservation, original);

        Assert.True(snapshot.PreArrivalFlags.ReadyForArrival);
    }

    [Fact]
    public void Round_trip_through_domain_keeps_profile_data()
    {
        var original = SampleSnapshot();

        var snapshot = LegacyPmsMapper.ToSnapshot(LegacyPmsMapper.ToDomain(original), original);

        Assert.Equal("Stone", snapshot.GuestProfile.LastName);
        Assert.True(snapshot.TermsAcknowledged);
    }

    private static LegacyPmsReservationSnapshot SampleSnapshot() => new(
        FolioId: "ABC123",
        GuestProfile: new LegacyGuestProfile("Ava", "Stone", "ava@example.com", "555-0100"),
        PreArrivalFlags: new LegacyPreArrivalFlags(true, true, false),
        AuthorizationVoucher: "VCHR-ABC123-001",
        LinkedFolioOccupants: [new LegacyLinkedFolioOccupant("Mia", "Stone", new DateOnly(2015, 6, 1))],
        ContactMatrix: new LegacyContactMatrix(false, true, false),
        TravelDocumentEntries: [new LegacyTravelDocumentEntry("PASSPORT", "X1", new DateOnly(2030, 1, 1))],
        TermsAcknowledged: true,
        MarketingConsent: false);
}
