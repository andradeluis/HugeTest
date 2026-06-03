namespace PreArrivalCheckIn.Domain.Reservations;

public sealed record Occupant(
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth);
