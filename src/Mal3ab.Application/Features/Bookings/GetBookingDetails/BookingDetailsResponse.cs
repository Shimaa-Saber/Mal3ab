using Mal3ab.Domain.Enums;

namespace Mal3ab.Application.Features.Bookings.GetBookingDetails;

public record BookingDetailsResponse(
    Guid Id,
    string? Code,
    BookingStatus Status,
    string VenueName,
    string Area,
    string PitchName,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    decimal PricePerHour,
    decimal ServiceFee,
    decimal TotalAmount,
    decimal DepositAmount,
    int HoldSecondsRemaining);
