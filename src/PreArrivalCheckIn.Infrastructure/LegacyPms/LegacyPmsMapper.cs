using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Infrastructure.LegacyPms;

internal static class LegacyPmsMapper
{
    public static Reservation ToDomain(LegacyPmsReservationSnapshot snapshot)
    {
        return new(
            reservationCode: snapshot.FolioId,
            guest: new GuestProfile(
                snapshot.GuestProfile.FirstName,
                snapshot.GuestProfile.LastName,
                snapshot.GuestProfile.Email,
                snapshot.GuestProfile.Phone),
            occupants: snapshot.LinkedFolioOccupants
                .Select(o => new Occupant(o.FirstName, o.LastName, o.DateOfBirth)),
            contactPreferences: new ContactPreferences(
                snapshot.ContactMatrix.SmsChannel,
                snapshot.ContactMatrix.EmailChannel,
                snapshot.ContactMatrix.VoiceChannel),
            travelDocuments: snapshot.TravelDocumentEntries
                .Select(d => new TravelDocument(d.DocType, d.DocNumber, d.Expiry)),
            consentToTerms: snapshot.TermsAcknowledged,
            marketingOptIn: snapshot.MarketingConsent,
            readyForArrival: snapshot.PreArrivalFlags.ReadyForArrival);
    }

    public static LegacyPmsReservationSnapshot ToSnapshot(
        Reservation reservation,
        LegacyPmsReservationSnapshot original)
    {
        return original with
        {
            GuestProfile = new LegacyGuestProfile(
            reservation.Guest.FirstName,
            reservation.Guest.LastName,
            reservation.Guest.Email,
            reservation.Guest.Phone),
            PreArrivalFlags = new LegacyPreArrivalFlags(
            reservation.CanCheckIn,
            reservation.ProfileComplete,
            reservation.ReadyForArrival),
            LinkedFolioOccupants = reservation.Occupants
            .Select(o => new LegacyLinkedFolioOccupant(o.FirstName, o.LastName, o.DateOfBirth))
            .ToList(),
            ContactMatrix = new LegacyContactMatrix(
            reservation.ContactPreferences.PreferSms,
            reservation.ContactPreferences.PreferEmail,
            reservation.ContactPreferences.PreferPhone),
            TravelDocumentEntries = reservation.TravelDocuments
            .Select(d => new LegacyTravelDocumentEntry(d.DocumentType, d.DocumentNumber, d.ExpiryDate))
            .ToList(),
            TermsAcknowledged = reservation.ConsentToTerms,
            MarketingConsent = reservation.MarketingOptIn,
        };
    }
}
