namespace PreArrivalCheckIn.Infrastructure.LegacyPms;

internal interface ILegacyPmsGateway
{
    Task<LegacyPmsReservationSnapshot?> FindAsync(
        string folioId,
        CancellationToken cancellationToken);

    Task SaveAsync(
        LegacyPmsReservationSnapshot snapshot,
        CancellationToken cancellationToken);
}
