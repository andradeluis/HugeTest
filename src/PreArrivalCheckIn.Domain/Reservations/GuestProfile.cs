namespace PreArrivalCheckIn.Domain.Reservations;

public sealed record GuestProfile(
    string FirstName,
    string LastName,
    string? Email,
    string? Phone);
