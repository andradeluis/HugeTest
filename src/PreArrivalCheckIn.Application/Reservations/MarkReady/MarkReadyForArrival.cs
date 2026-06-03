using FluentValidation;
using MediatR;
using PreArrivalCheckIn.Application.Abstractions;
using PreArrivalCheckIn.Application.Reservations.Dtos;
using PreArrivalCheckIn.Application.Reservations.Mapping;
using PreArrivalCheckIn.Domain.Exceptions;

namespace PreArrivalCheckIn.Application.Reservations.MarkReady;

public sealed record MarkReadyForArrivalCommand(string ReservationCode)
    : IRequest<PreArrivalStatusDto>;

public sealed class MarkReadyForArrivalCommandValidator
    : AbstractValidator<MarkReadyForArrivalCommand>
{
    public MarkReadyForArrivalCommandValidator()
    {
        RuleFor(c => c.ReservationCode)
            .NotEmpty()
            .WithMessage("reservationCode must be provided.");
    }
}

public sealed class MarkReadyForArrivalCommandHandler(IReservationRepository repository)
    : IRequestHandler<MarkReadyForArrivalCommand, PreArrivalStatusDto>
{
    public async Task<PreArrivalStatusDto> Handle(
        MarkReadyForArrivalCommand request, CancellationToken cancellationToken)
    {
        var reservation = await repository.GetByCodeAsync(request.ReservationCode, cancellationToken)
            ?? throw new NotFoundException($"No reservation was found for code '{request.ReservationCode}'.");

        reservation.MarkReadyForArrival();
        await repository.SaveAsync(reservation, cancellationToken);

        return ReservationDtoMapper.ToStatus(reservation);
    }
}
