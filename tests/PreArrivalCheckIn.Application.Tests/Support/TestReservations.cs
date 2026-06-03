using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Application.Tests.Support;

internal static class TestReservations
{
    public static Reservation Pending(string code = "DEF456")
    {
        return new(
            code,
            new GuestProfile("Liam", "Reed", null, null),
            [], ContactPreferences.None, [],
            consentToTerms: false, marketingOptIn: false, readyForArrival: false);
    }

    public static Reservation ProfileComplete(string code = "ABC123")
    {
        return new(
            code,
            new GuestProfile("Ava", "Stone", "ava@example.com", "555-0100"),
            [], new ContactPreferences(false, true, false), [],
            consentToTerms: true, marketingOptIn: false, readyForArrival: false);
    }

    public static Reservation Ready(string code = "GHI789")
    {
        return new(
            code,
            new GuestProfile("Noah", "Patel", "noah@example.com", "555-0199"),
            [], new ContactPreferences(false, true, false), [],
            consentToTerms: true, marketingOptIn: true, readyForArrival: true);
    }
}
