namespace PreArrivalCheckIn.Application.Reservations.Dtos;

public sealed record PreArrivalStatusDto(
    string ReservationCode,
    bool CanCheckIn,
    bool ProfileComplete,
    bool ReadyForArrival,
    string CheckInState,
    IReadOnlyList<string> RequiredActions);

public sealed record PreArrivalProfileDto(
    string ReservationCode,
    GuestDto Guest,
    IReadOnlyList<OccupantDto> Occupants,
    ContactPreferencesDto ContactPreferences,
    IReadOnlyList<TravelDocumentDto> TravelDocuments,
    bool ConsentToTerms,
    bool MarketingOptIn);

public sealed record GuestDto(
    string FirstName,
    string LastName,
    string? Email,
    string? Phone);

public sealed record OccupantDto(
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth);

public sealed record ContactPreferencesDto(
    bool PreferSms,
    bool PreferEmail,
    bool PreferPhone);

public sealed record TravelDocumentDto(
    string DocumentType,
    string DocumentNumber,
    DateOnly? ExpiryDate);
