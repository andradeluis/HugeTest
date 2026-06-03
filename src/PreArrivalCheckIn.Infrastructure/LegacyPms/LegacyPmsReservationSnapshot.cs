namespace PreArrivalCheckIn.Infrastructure.LegacyPms;

internal sealed record LegacyPmsReservationSnapshot(
    string FolioId,
    LegacyGuestProfile GuestProfile,
    LegacyPreArrivalFlags PreArrivalFlags,
    string AuthorizationVoucher,
    IReadOnlyList<LegacyLinkedFolioOccupant> LinkedFolioOccupants,
    LegacyContactMatrix ContactMatrix,
    IReadOnlyList<LegacyTravelDocumentEntry> TravelDocumentEntries,
    bool TermsAcknowledged,
    bool MarketingConsent);

internal sealed record LegacyGuestProfile(string FirstName, string LastName, string? Email, string? Phone);

internal sealed record LegacyPreArrivalFlags(bool CanCheckIn, bool ProfileComplete, bool ReadyForArrival);

internal sealed record LegacyLinkedFolioOccupant(string FirstName, string LastName, DateOnly? DateOfBirth);

internal sealed record LegacyContactMatrix(bool SmsChannel, bool EmailChannel, bool VoiceChannel);

internal sealed record LegacyTravelDocumentEntry(string DocType, string DocNumber, DateOnly? Expiry);
