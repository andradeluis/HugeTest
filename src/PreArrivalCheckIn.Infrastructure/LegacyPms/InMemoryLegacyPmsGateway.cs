using System.Collections.Concurrent;

namespace PreArrivalCheckIn.Infrastructure.LegacyPms;

internal sealed class InMemoryLegacyPmsGateway
    : ILegacyPmsGateway
{
    private readonly ConcurrentDictionary<string, LegacyPmsReservationSnapshot> folios;

    public InMemoryLegacyPmsGateway()
    {
        folios = new ConcurrentDictionary<string, LegacyPmsReservationSnapshot>(StringComparer.OrdinalIgnoreCase);
        foreach (var seed in SeedData())
        {
            folios[seed.FolioId] = seed;
        }
    }

    public Task<LegacyPmsReservationSnapshot?> FindAsync(string folioId, CancellationToken cancellationToken)
    {
        return Task.FromResult(folios.TryGetValue(folioId, out var snapshot) ? snapshot : null);
    }

    public Task SaveAsync(LegacyPmsReservationSnapshot snapshot, CancellationToken cancellationToken)
    {
        folios[snapshot.FolioId] = snapshot;
        return Task.CompletedTask;
    }

    private static IEnumerable<LegacyPmsReservationSnapshot> SeedData()
    {
        // Seed ABC123: Profile complete, awaiting the guest's ready confirmation.
        yield return new LegacyPmsReservationSnapshot(
            FolioId: "ABC123",
            GuestProfile: new LegacyGuestProfile("Ava", "Stone", "ava.stone@example.com", "555-0100"),
            PreArrivalFlags: new LegacyPreArrivalFlags(CanCheckIn: true, ProfileComplete: true, ReadyForArrival: false),
            AuthorizationVoucher: "VCHR-ABC123-001",
            LinkedFolioOccupants: [new LegacyLinkedFolioOccupant("Mia", "Stone", new DateOnly(2015, 6, 1))],
            ContactMatrix: new LegacyContactMatrix(SmsChannel: true, EmailChannel: true, VoiceChannel: false),
            TravelDocumentEntries: [new LegacyTravelDocumentEntry("PASSPORT", "X1234567", new DateOnly(2030, 1, 1))],
            TermsAcknowledged: true,
            MarketingConsent: false);

        // Seed DEF456: Pending, profile still incomplete.
        yield return new LegacyPmsReservationSnapshot(
            FolioId: "DEF456",
            GuestProfile: new LegacyGuestProfile("Liam", "Reed", null, null),
            PreArrivalFlags: new LegacyPreArrivalFlags(CanCheckIn: false, ProfileComplete: false, ReadyForArrival: false),
            AuthorizationVoucher: "VCHR-DEF456-001",
            LinkedFolioOccupants: [],
            ContactMatrix: new LegacyContactMatrix(SmsChannel: false, EmailChannel: false, VoiceChannel: false),
            TravelDocumentEntries: [],
            TermsAcknowledged: false,
            MarketingConsent: false);

        // Seed GHI789: Already marked ready for arrival.
        yield return new LegacyPmsReservationSnapshot(
            FolioId: "GHI789",
            GuestProfile: new LegacyGuestProfile("Noah", "Patel", "noah.patel@example.com", "555-0199"),
            PreArrivalFlags: new LegacyPreArrivalFlags(CanCheckIn: true, ProfileComplete: true, ReadyForArrival: true),
            AuthorizationVoucher: "VCHR-GHI789-001",
            LinkedFolioOccupants: [],
            ContactMatrix: new LegacyContactMatrix(SmsChannel: false, EmailChannel: true, VoiceChannel: false),
            TravelDocumentEntries: [new LegacyTravelDocumentEntry("PASSPORT", "Y7654321", new DateOnly(2029, 5, 1))],
            TermsAcknowledged: true,
            MarketingConsent: true);
    }
}
