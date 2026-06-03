using PreArrivalCheckIn.Domain.Exceptions;

namespace PreArrivalCheckIn.Domain.Reservations;

public sealed class Reservation
{
    private readonly List<Occupant> _occupants;
    private readonly List<TravelDocument> _travelDocuments;

    public Reservation(
        string reservationCode,
        GuestProfile guest,
        IEnumerable<Occupant> occupants,
        ContactPreferences contactPreferences,
        IEnumerable<TravelDocument> travelDocuments,
        bool consentToTerms,
        bool marketingOptIn,
        bool readyForArrival)
    {
        if (string.IsNullOrWhiteSpace(reservationCode))
            throw new ArgumentException("Reservation code is required.", nameof(reservationCode));

        ReservationCode = reservationCode;
        Guest = guest;
        _occupants = occupants.ToList();
        ContactPreferences = contactPreferences;
        _travelDocuments = travelDocuments.ToList();
        ConsentToTerms = consentToTerms;
        MarketingOptIn = marketingOptIn;
        ReadyForArrival = readyForArrival;
    }

    public string ReservationCode { get; }
    public GuestProfile Guest { get; private set; }
    public IReadOnlyList<Occupant> Occupants => _occupants;
    public ContactPreferences ContactPreferences { get; private set; }
    public IReadOnlyList<TravelDocument> TravelDocuments => _travelDocuments;
    public bool ConsentToTerms { get; private set; }
    public bool MarketingOptIn { get; private set; }
    public bool ReadyForArrival { get; private set; }

    public bool ProfileComplete => ConsentToTerms && ContactPreferences.HasAnyChannel;

    public bool CanCheckIn => ProfileComplete || ReadyForArrival;

    public CheckInState State =>
        ReadyForArrival ? CheckInState.Ready
        : ProfileComplete ? CheckInState.ProfileComplete
        : CheckInState.Pending;

    public void UpdateProfile(
        GuestProfile guest,
        IEnumerable<Occupant> occupants,
        ContactPreferences contactPreferences,
        IEnumerable<TravelDocument> travelDocuments,
        bool consentToTerms,
        bool marketingOptIn)
    {
        if (ReadyForArrival)
        {
            throw new ConflictException("Profile cannot be changed after the reservation is marked ready for arrival.");
        }

        Guest = guest;
        _occupants.Clear();
        _occupants.AddRange(occupants);
        ContactPreferences = contactPreferences;
        _travelDocuments.Clear();
        _travelDocuments.AddRange(travelDocuments);
        ConsentToTerms = consentToTerms;
        MarketingOptIn = marketingOptIn;
    }

    public void MarkReadyForArrival()
    {
        if (ReadyForArrival)
        {
            throw new ConflictException("Reservation is already marked ready for arrival.");
        }

        if (!ProfileComplete)
        {
            throw new ConflictException("Profile must be complete before the reservation can be marked ready for arrival.");
        }

        ReadyForArrival = true;
    }

    public IReadOnlyList<string> RequiredActions()
    {
        if (ReadyForArrival)
            return [];

        if (ProfileComplete)
            return ["mark-ready-for-arrival"];

        var actions = new List<string>();
        if (string.IsNullOrWhiteSpace(Guest.FirstName) || string.IsNullOrWhiteSpace(Guest.LastName))
            actions.Add("provide-guest-name");
        if (!ContactPreferences.HasAnyChannel)
            actions.Add("select-contact-preference");
        if (!ConsentToTerms)
            actions.Add("accept-terms");
        if (_travelDocuments.Count == 0)
            actions.Add("add-travel-document");
        if (actions.Count == 0)
            actions.Add("complete-profile");
        return actions;
    }
}
