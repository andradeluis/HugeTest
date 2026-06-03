using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using Xunit;

namespace PreArrivalCheckIn.Api.Tests;

public class PreArrivalEndpointsTests
{
    private static readonly string[] LegacyTerms =
    [
        "FolioId",
        "GuestProfile",
        "PreArrivalFlags",
        "AuthorizationVoucher",
        "LinkedFolioOccupants",
        "Folio",
        "Voucher"
    ];

    [Fact]
    public async Task Get_status_returns_public_shape_without_legacy_terms()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/pre-arrival/ABC123/status");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<PreArrivalStatusDto>();
        Assert.Equal("ABC123", body!.ReservationCode);
        Assert.Equal("profile-complete", body.CheckInState);
        AssertNoLegacyTerms(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Get_status_returns_404_for_unknown_reservation()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .GetAsync("/api/pre-arrival/NOPE99/status");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_status_returns_400_for_blank_reservation_code()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .GetAsync("/api/pre-arrival/%20/status");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_profile_returns_clean_contract()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/pre-arrival/ABC123/profile");

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<PreArrivalProfileDto>();
        Assert.Equal("Ava", body!.Guest.FirstName);
        AssertNoLegacyTerms(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Get_profile_returns_404_for_unknown_reservation()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .GetAsync("/api/pre-arrival/NOPE99/profile");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_profile_updates_and_returns_clean_contract()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync("/api/pre-arrival/ABC123/profile", ValidUpdateBody());

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<PreArrivalProfileDto>();
        Assert.Equal("Samantha", body!.Guest.FirstName);
        AssertNoLegacyTerms(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Put_profile_returns_400_for_invalid_payload()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PutAsJsonAsync(
                "/api/pre-arrival/ABC123/profile",
                new
                {
                    firstName = "",
                    lastName = "Stone",
                    consentToTerms = true,
                    marketingOptIn = false
                });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_profile_returns_404_for_unknown_reservation()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PutAsJsonAsync(
                "/api/pre-arrival/NOPE99/profile",
                ValidUpdateBody());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Put_profile_returns_409_when_reservation_already_ready()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PutAsJsonAsync(
                "/api/pre-arrival/GHI789/profile",
                ValidUpdateBody());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_ready_marks_reservation_ready()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.PostAsync("/api/pre-arrival/ABC123/ready", null);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<PreArrivalStatusDto>();
        Assert.True(body!.ReadyForArrival);
        Assert.Equal("ready", body.CheckInState);
        AssertNoLegacyTerms(await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Post_ready_returns_404_for_unknown_reservation()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PostAsync("/api/pre-arrival/NOPE99/ready", null);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_ready_returns_409_when_profile_incomplete()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PostAsync("/api/pre-arrival/DEF456/ready", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Post_ready_returns_409_when_already_ready()
    {
        using var factory = new WebApplicationFactory<Program>();

        var response = await factory
            .CreateClient()
            .PostAsync("/api/pre-arrival/GHI789/ready", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static object ValidUpdateBody() => new
    {
        firstName = "Samantha",
        lastName = "Stone",
        email = "samantha.stone@example.com",
        phone = "555-0200",
        contactPreferences = new { preferSms = false, preferEmail = true, preferPhone = false },
        consentToTerms = true,
        marketingOptIn = false
    };

    private static void AssertNoLegacyTerms(string body)
    {
        foreach (var term in LegacyTerms)
        {
            Assert.DoesNotContain(term, body, StringComparison.OrdinalIgnoreCase);
        }
    }
}
