using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Application.Reservations.Mapping;

public static class ReservationDtoMapper
{
    public static PreArrivalStatusDto ToStatus(Reservation reservation) => new(
        ReservationCode: reservation.ReservationCode,
        CanCheckIn: reservation.CanCheckIn,
        ProfileComplete: reservation.ProfileComplete,
        ReadyForArrival: reservation.ReadyForArrival,
        CheckInState: ToWireState(reservation.State),
        RequiredActions: reservation.RequiredActions());

    public static PreArrivalProfileDto ToProfile(Reservation reservation) => new(
        ReservationCode: reservation.ReservationCode,
        Guest: new GuestDto(
            reservation.Guest.FirstName,
            reservation.Guest.LastName,
            reservation.Guest.Email,
            reservation.Guest.Phone),
        Occupants: reservation.Occupants
            .Select(o => new OccupantDto(o.FirstName, o.LastName, o.DateOfBirth))
            .ToList(),
        ContactPreferences: new ContactPreferencesDto(
            reservation.ContactPreferences.PreferSms,
            reservation.ContactPreferences.PreferEmail,
            reservation.ContactPreferences.PreferPhone),
        TravelDocuments: reservation.TravelDocuments
            .Select(d => new TravelDocumentDto(d.DocumentType, d.DocumentNumber, d.ExpiryDate))
            .ToList(),
        ConsentToTerms: reservation.ConsentToTerms,
        MarketingOptIn: reservation.MarketingOptIn);

    private static string ToWireState(CheckInState state) => state switch
    {
        CheckInState.Ready => "ready",
        CheckInState.ProfileComplete => "profile-complete",
        _ => "pending"
    };
}
