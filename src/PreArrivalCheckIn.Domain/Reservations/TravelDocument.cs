namespace PreArrivalCheckIn.Domain.Reservations;

public sealed record TravelDocument(
    string DocumentType,
    string DocumentNumber,
    DateOnly? ExpiryDate);
