namespace Mal3ab.Application.Features.Bookings;

public static class BookingPolicy
{
    public const decimal ServiceFee = 20m;
    public const decimal DepositAmount = 100m;
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(10);
}
