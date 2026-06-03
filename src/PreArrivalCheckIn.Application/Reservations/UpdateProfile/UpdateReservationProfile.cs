using FluentValidation;
using MediatR;
using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.Mapping;
using PreArrivalCheckIn.Domain.Exceptions;
using PreArrivalCheckIn.Domain.Reservations;

namespace PreArrivalCheckIn.Application.Reservations.UpdateProfile;

public sealed record UpdateReservationProfileCommand(
    string ReservationCode,
    string FirstName,
    string LastName,
    string? Email,
    string? Phone,
    IReadOnlyList<OccupantDto>? Occupants,
    ContactPreferencesDto? ContactPreferences,
    IReadOnlyList<TravelDocumentDto>? TravelDocuments,
    bool ConsentToTerms,
    bool MarketingOptIn) : IRequest<PreArrivalProfileDto>;

public sealed class UpdateReservationProfileCommandValidator
    : AbstractValidator<UpdateReservationProfileCommand>
{
    private const string PhonePattern = @"^\+?[0-9\s().-]{3,}$";

    public UpdateReservationProfileCommandValidator()
    {
        RuleFor(c => c.ReservationCode)
            .NotEmpty()
            .WithMessage("reservationCode must be provided.");

        RuleFor(c => c.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.LastName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Email)
            .EmailAddress()
            .MaximumLength(254)
            .When(c => !string.IsNullOrWhiteSpace(c.Email));

        RuleFor(c => c.Phone)
            .Matches(PhonePattern)
            .WithMessage("'Phone' is not a valid phone number.")
            .MaximumLength(30)
            .When(c => !string.IsNullOrWhiteSpace(c.Phone));

        RuleForEach(c => c.Occupants)
            .SetValidator(new OccupantDtoValidator());

        RuleForEach(c => c.TravelDocuments)
            .SetValidator(new TravelDocumentDtoValidator());
    }
}

public sealed class OccupantDtoValidator
    : AbstractValidator<OccupantDto>
{
    public OccupantDtoValidator()
    {
        RuleFor(o => o.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(o => o.LastName)
            .NotEmpty()
            .MaximumLength(100);
    }
}

public sealed class TravelDocumentDtoValidator
    : AbstractValidator<TravelDocumentDto>
{
    public TravelDocumentDtoValidator()
    {
        RuleFor(d => d.DocumentType)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(d => d.DocumentNumber)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(d => d.ExpiryDate)
            .Must(date => date is null || date.Value >= DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Travel document expiry date cannot be in the past.");
    }
}

public sealed class UpdateReservationProfileCommandHandler(IReservationRepository repository)
    : IRequestHandler<UpdateReservationProfileCommand, PreArrivalProfileDto>
{
    public async Task<PreArrivalProfileDto> Handle(
        UpdateReservationProfileCommand request, CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByCodeAsync(request.ReservationCode, cancellationToken)
            ?? throw new NotFoundException($"No reservation was found for code '{request.ReservationCode}'.");

        reservation.UpdateProfile(
            new GuestProfile(request.FirstName, request.LastName, Trimmed(request.Email), Trimmed(request.Phone)),
            (request.Occupants ?? []).Select(o => new Occupant(o.FirstName, o.LastName, o.DateOfBirth)),
            request.ContactPreferences is { } prefs
                ? new ContactPreferences(prefs.PreferSms, prefs.PreferEmail, prefs.PreferPhone)
                : ContactPreferences.None,
            (request.TravelDocuments ?? []).Select(d => new TravelDocument(d.DocumentType, d.DocumentNumber, d.ExpiryDate)),
            request.ConsentToTerms,
            request.MarketingOptIn);

        await repository.SaveAsync(reservation, cancellationToken);
        return ReservationDtoMapper.ToProfile(reservation);
    }

    private static string? Trimmed(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
