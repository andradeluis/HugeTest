using FluentValidation;
using MediatR;
using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.Mapping;
using PreArrivalCheckIn.Domain.Exceptions;

namespace PreArrivalCheckIn.Application.Reservations.GetProfile;

public sealed record GetReservationProfileQuery(string ReservationCode)
    : IRequest<PreArrivalProfileDto>;

public sealed class GetReservationProfileQueryValidator
    : AbstractValidator<GetReservationProfileQuery>
{
    public GetReservationProfileQueryValidator()
    {
        RuleFor(q => q.ReservationCode)
            .NotEmpty()
            .WithMessage("reservationCode must be provided.");
    }
}

public sealed class GetReservationProfileQueryHandler(IReservationRepository repository)
    : IRequestHandler<GetReservationProfileQuery, PreArrivalProfileDto>
{
    public async Task<PreArrivalProfileDto> Handle(
        GetReservationProfileQuery request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByCodeAsync(request.ReservationCode, cancellationToken)
            ?? throw new NotFoundException($"No reservation was found for code '{request.ReservationCode}'.");

        return ReservationDtoMapper.ToProfile(reservation);
    }
}
