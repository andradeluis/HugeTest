using FluentValidation;
using PreArrivalCheckIn.Application.Behaviors;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.GetStatus;
using PreArrivalCheckIn.Application.Reservations.UpdateProfile;
using Xunit;

namespace PreArrivalCheckIn.Application.Tests;

public class ReservationValidationTests
{
    private static readonly UpdateReservationProfileCommandValidator UpdateValidator = new();

    [Fact]
    public void Update_validator_accepts_a_complete_valid_command()
    {
        Assert.True(UpdateValidator.Validate(ValidUpdate()).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_blank_first_name()
    {
        Assert.False(UpdateValidator.Validate(ValidUpdate() with { FirstName = " " }).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_invalid_email()
    {
        Assert.False(UpdateValidator.Validate(ValidUpdate() with { Email = "not-an-email" }).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_invalid_phone()
    {
        Assert.False(UpdateValidator.Validate(ValidUpdate() with { Phone = "definitely-not-a-phone" }).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_first_name_over_max_length()
    {
        Assert.False(UpdateValidator.Validate(ValidUpdate() with { FirstName = new string('a', 101) }).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_travel_document_with_past_expiry()
    {
        var pastDoc = new TravelDocumentDto("PASSPORT", "X1", DateOnly.FromDateTime(DateTime.Now).AddDays(-1));

        Assert.False(UpdateValidator.Validate(ValidUpdate() with { TravelDocuments = [pastDoc] }).IsValid);
    }

    [Fact]
    public void Update_validator_rejects_occupant_with_missing_name()
    {
        var occupant = new OccupantDto("", "Doe", null);

        Assert.False(UpdateValidator.Validate(ValidUpdate() with { Occupants = [occupant] }).IsValid);
    }

    [Fact]
    public void Status_validator_rejects_blank_reservation_code()
    {
        var result = new GetReservationStatusQueryValidator().Validate(new GetReservationStatusQuery(" "));

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task ValidationBehavior_throws_when_a_validator_fails()
    {
        var behavior = new ValidationBehavior<GetReservationStatusQuery, object>(
            [new GetReservationStatusQueryValidator()]);

        await Assert.ThrowsAsync<ValidationException>(() => behavior.Handle(
            new GetReservationStatusQuery(" "),
            () => Task.FromResult(new object()),
            CancellationToken.None));
    }

    [Fact]
    public async Task ValidationBehavior_invokes_next_when_validation_passes()
    {
        var behavior = new ValidationBehavior<GetReservationStatusQuery, string>(
            [new GetReservationStatusQueryValidator()]);

        var result = await behavior.Handle(
            new GetReservationStatusQuery("ABC123"),
            () => Task.FromResult("ok"),
            CancellationToken.None);

        Assert.Equal("ok", result);
    }

    private static UpdateReservationProfileCommand ValidUpdate() => new(
        ReservationCode: "ABC123",
        FirstName: "Ava",
        LastName: "Stone",
        Email: "ava@example.com",
        Phone: "555-0100",
        Occupants: null,
        ContactPreferences: new ContactPreferencesDto(false, true, false),
        TravelDocuments: null,
        ConsentToTerms: true,
        MarketingOptIn: false);
}
