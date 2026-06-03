using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.GetProfile;
using PreArrivalCheckIn.Application.Reservations.GetStatus;
using PreArrivalCheckIn.Application.Reservations.MarkReady;
using PreArrivalCheckIn.Application.Reservations.UpdateProfile;
using PreArrivalCheckIn.Application.Tests.Support;
using PreArrivalCheckIn.Domain.Exceptions;
using Xunit;

namespace PreArrivalCheckIn.Application.Tests;

public class ReservationHandlerTests
{
    [Fact]
    public async Task GetStatus_returns_dto_for_known_reservation()
    {
        var handler = new GetReservationStatusQueryHandler(
            new FakeReservationRepository(TestReservations.ProfileComplete()));

        var dto = await handler.Handle(new GetReservationStatusQuery("ABC123"), CancellationToken.None);

        Assert.Equal("ABC123", dto.ReservationCode);
        Assert.Equal("profile-complete", dto.CheckInState);
    }

    [Fact]
    public async Task GetStatus_throws_not_found_for_unknown_reservation()
    {
        var handler = new GetReservationStatusQueryHandler(new FakeReservationRepository());

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetReservationStatusQuery("NOPE99"), CancellationToken.None));
    }

    [Fact]
    public async Task GetProfile_returns_dto_for_known_reservation()
    {
        var handler = new GetReservationProfileQueryHandler(
            new FakeReservationRepository(TestReservations.ProfileComplete()));

        var dto = await handler.Handle(new GetReservationProfileQuery("ABC123"), CancellationToken.None);

        Assert.Equal("Ava", dto.Guest.FirstName);
    }

    [Fact]
    public async Task GetProfile_throws_not_found_for_unknown_reservation()
    {
        var handler = new GetReservationProfileQueryHandler(new FakeReservationRepository());

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new GetReservationProfileQuery("NOPE99"), CancellationToken.None));
    }

    [Fact]
    public async Task MarkReady_marks_complete_reservation_and_persists()
    {
        var repository = new FakeReservationRepository(TestReservations.ProfileComplete());
        var handler = new MarkReadyForArrivalCommandHandler(repository);

        var dto = await handler.Handle(new MarkReadyForArrivalCommand("ABC123"), CancellationToken.None);

        Assert.True(dto.ReadyForArrival);
        Assert.Equal("ready", dto.CheckInState);
        Assert.NotNull(repository.Saved);
        Assert.True(repository.Saved!.ReadyForArrival);
    }

    [Fact]
    public async Task MarkReady_throws_conflict_when_profile_incomplete()
    {
        var handler = new MarkReadyForArrivalCommandHandler(
            new FakeReservationRepository(TestReservations.Pending()));

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.Handle(new MarkReadyForArrivalCommand("DEF456"), CancellationToken.None));
    }

    [Fact]
    public async Task MarkReady_throws_conflict_when_already_ready()
    {
        var handler = new MarkReadyForArrivalCommandHandler(
            new FakeReservationRepository(TestReservations.Ready()));

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.Handle(new MarkReadyForArrivalCommand("GHI789"), CancellationToken.None));
    }

    [Fact]
    public async Task MarkReady_throws_not_found_for_unknown_reservation()
    {
        var handler = new MarkReadyForArrivalCommandHandler(new FakeReservationRepository());

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(new MarkReadyForArrivalCommand("NOPE99"), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateProfile_persists_changes_and_returns_dto()
    {
        var repository = new FakeReservationRepository(TestReservations.Pending());
        var handler = new UpdateReservationProfileCommandHandler(repository);

        var dto = await handler.Handle(CompleteUpdate("DEF456"), CancellationToken.None);

        Assert.Equal("Ava", dto.Guest.FirstName);
        Assert.NotNull(repository.Saved);
        Assert.True(repository.Saved!.ProfileComplete);
    }

    [Fact]
    public async Task UpdateProfile_throws_conflict_when_reservation_already_ready()
    {
        var handler = new UpdateReservationProfileCommandHandler(
            new FakeReservationRepository(TestReservations.Ready()));

        await Assert.ThrowsAsync<ConflictException>(
            () => handler.Handle(CompleteUpdate("GHI789"), CancellationToken.None));
    }

    [Fact]
    public async Task UpdateProfile_throws_not_found_for_unknown_reservation()
    {
        var handler = new UpdateReservationProfileCommandHandler(new FakeReservationRepository());

        await Assert.ThrowsAsync<NotFoundException>(
            () => handler.Handle(CompleteUpdate("NOPE99"), CancellationToken.None));
    }

    private static UpdateReservationProfileCommand CompleteUpdate(string code) => new(
        ReservationCode: code,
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
