using PreArrivalCheckIn.Application.Reservations.Mapping;
using PreArrivalCheckIn.Application.Tests.Support;
using Xunit;

namespace PreArrivalCheckIn.Application.Tests;

public class ReservationDtoMapperTests
{
    [Fact]
    public void ToStatus_maps_state_and_required_actions()
    {
        var dto = ReservationDtoMapper.ToStatus(TestReservations.ProfileComplete());

        Assert.Equal("ABC123", dto.ReservationCode);
        Assert.True(dto.ProfileComplete);
        Assert.False(dto.ReadyForArrival);
        Assert.Equal("profile-complete", dto.CheckInState);
        Assert.Equal(new[] { "mark-ready-for-arrival" }, dto.RequiredActions);
    }

    [Fact]
    public void ToStatus_renders_ready_state()
    {
        var dto = ReservationDtoMapper.ToStatus(TestReservations.Ready());

        Assert.Equal("ready", dto.CheckInState);
        Assert.Empty(dto.RequiredActions);
    }

    [Fact]
    public void ToProfile_maps_all_fields()
    {
        var dto = ReservationDtoMapper.ToProfile(TestReservations.ProfileComplete());

        Assert.Equal("ABC123", dto.ReservationCode);
        Assert.Equal("Ava", dto.Guest.FirstName);
        Assert.True(dto.ContactPreferences.PreferEmail);
        Assert.True(dto.ConsentToTerms);
    }
}
