using FluentValidation;
using MediatR;
using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.Mapping;
using PreArrivalCheckIn.Domain.Exceptions;

namespace PreArrivalCheckIn.Application.Reservations.GetStatus;

public sealed record GetReservationStatusQuery(string ReservationCode)
    : IRequest<PreArrivalStatusDto>;

public sealed class GetReservationStatusQueryValidator
    : AbstractValidator<GetReservationStatusQuery>
{
    public GetReservationStatusQueryValidator()
    {
        RuleFor(q => q.ReservationCode)
            .NotEmpty()
            .WithMessage("reservationCode must be provided.");
    }
}

public sealed class GetReservationStatusQueryHandler(IReservationRepository repository)
    : IRequestHandler<GetReservationStatusQuery, PreArrivalStatusDto>
{
    public async Task<PreArrivalStatusDto> Handle(
        GetReservationStatusQuery request,
        CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByCodeAsync(request.ReservationCode, cancellationToken)
            ?? throw new NotFoundException($"No reservation was found for code '{request.ReservationCode}'.");

        return ReservationDtoMapper.ToStatus(reservation);
    }
}
