namespace PreArrivalCheckIn.Domain.Reservations;

public sealed record ContactPreferences(
    bool PreferSms,
    bool PreferEmail,
    bool PreferPhone)
{
    public static ContactPreferences None { get; } = new(false, false, false);

    public bool HasAnyChannel => PreferSms || PreferEmail || PreferPhone;
}
