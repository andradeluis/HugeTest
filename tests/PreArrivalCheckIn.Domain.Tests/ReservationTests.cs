using PreArrivalCheckIn.Domain.Exceptions;
using PreArrivalCheckIn.Domain.Reservations;
using Xunit;

namespace PreArrivalCheckIn.Domain.Tests;

public class ReservationTests
{
    [Fact]
    public void Reservation_without_consent_is_pending()
    {
        var reservation = NewPending();

        Assert.Equal(CheckInState.Pending, reservation.State);
        Assert.False(reservation.ProfileComplete);
        Assert.False(reservation.CanCheckIn);
    }

    [Fact]
    public void Reservation_with_consent_and_a_contact_channel_is_profile_complete()
    {
        var reservation = NewComplete();

        Assert.Equal(CheckInState.ProfileComplete, reservation.State);
        Assert.True(reservation.ProfileComplete);
        Assert.True(reservation.CanCheckIn);
    }

    [Fact]
    public void Reservation_marked_ready_reports_ready_state()
    {
        var reservation = NewReady();

        Assert.Equal(CheckInState.Ready, reservation.State);
        Assert.True(reservation.ReadyForArrival);
    }

    [Fact]
    public void Constructor_rejects_blank_reservation_code()
    {
        Assert.Throws<ArgumentException>(() => new Reservation(
            " ", new GuestProfile("A", "B", null, null), [], ContactPreferences.None, [],
            consentToTerms: false, marketingOptIn: false, readyForArrival: false));
    }

    [Fact]
    public void MarkReadyForArrival_succeeds_when_profile_complete()
    {
        var reservation = NewComplete();

        reservation.MarkReadyForArrival();

        Assert.True(reservation.ReadyForArrival);
        Assert.Equal(CheckInState.Ready, reservation.State);
    }

    [Fact]
    public void MarkReadyForArrival_throws_when_profile_incomplete()
    {
        var reservation = NewPending();

        Assert.Throws<ConflictException>(() => reservation.MarkReadyForArrival());
    }

    [Fact]
    public void MarkReadyForArrival_throws_when_already_ready()
    {
        var reservation = NewReady();

        Assert.Throws<ConflictException>(() => reservation.MarkReadyForArrival());
    }

    [Fact]
    public void UpdateProfile_throws_when_reservation_already_ready()
    {
        var reservation = NewReady();

        Assert.Throws<ConflictException>(() => reservation.UpdateProfile(
            new GuestProfile("New", "Name", null, null), [], EmailOnly(), [],
            consentToTerms: true, marketingOptIn: false));
    }

    [Fact]
    public void UpdateProfile_advances_pending_reservation_to_profile_complete()
    {
        var reservation = NewPending();

        reservation.UpdateProfile(
            new GuestProfile("Ava", "Stone", "ava@example.com", "555-0100"),
            [], EmailOnly(), [], consentToTerms: true, marketingOptIn: false);

        Assert.Equal(CheckInState.ProfileComplete, reservation.State);
    }

    [Fact]
    public void UpdateProfile_reverts_to_pending_when_consent_removed()
    {
        var reservation = NewComplete();

        reservation.UpdateProfile(
            reservation.Guest, [], EmailOnly(), [], consentToTerms: false, marketingOptIn: false);

        Assert.Equal(CheckInState.Pending, reservation.State);
    }

    [Fact]
    public void UpdateProfile_replaces_occupants_and_travel_documents()
    {
        var reservation = NewPending();

        reservation.UpdateProfile(
            reservation.Guest,
            [new Occupant("Mia", "Stone", new DateOnly(2015, 6, 1))],
            EmailOnly(),
            [new TravelDocument("PASSPORT", "X1", null)],
            consentToTerms: true, marketingOptIn: false);

        Assert.Single(reservation.Occupants);
        Assert.Single(reservation.TravelDocuments);
    }

    [Fact]
    public void RequiredActions_is_empty_when_ready()
    {
        Assert.Empty(NewReady().RequiredActions());
    }

    [Fact]
    public void RequiredActions_is_mark_ready_when_profile_complete()
    {
        Assert.Equal(new[] { "mark-ready-for-arrival" }, NewComplete().RequiredActions());
    }

    [Fact]
    public void RequiredActions_lists_missing_steps_when_pending()
    {
        var actions = NewPending().RequiredActions();

        Assert.Contains("select-contact-preference", actions);
        Assert.Contains("accept-terms", actions);
        Assert.Contains("add-travel-document", actions);
    }

    private static Reservation NewPending() => new(
        "ABC123",
        new GuestProfile("Ava", "Stone", "ava@example.com", "555-0100"),
        [], ContactPreferences.None, [],
        consentToTerms: false, marketingOptIn: false, readyForArrival: false);

    private static Reservation NewComplete() => new(
        "ABC123",
        new GuestProfile("Ava", "Stone", "ava@example.com", "555-0100"),
        [], EmailOnly(), [],
        consentToTerms: true, marketingOptIn: false, readyForArrival: false);

    private static Reservation NewReady() => new(
        "GHI789",
        new GuestProfile("Noah", "Patel", "noah@example.com", "555-0199"),
        [], EmailOnly(), [],
        consentToTerms: true, marketingOptIn: true, readyForArrival: true);

    private static ContactPreferences EmailOnly() => new(PreferSms: false, PreferEmail: true, PreferPhone: false);
}
