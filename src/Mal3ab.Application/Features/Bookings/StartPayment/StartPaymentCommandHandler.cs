using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Entities;
using Mal3ab.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Bookings.StartPayment;

public class StartPaymentCommandHandler(
    IApplicationDbContext db,
    ICurrentUser currentUser,
    IPaymentGateway gateway,
    TimeProvider timeProvider) : IRequestHandler<StartPaymentCommand, StartPaymentResponse>
{
    public async Task<StartPaymentResponse> Handle(
        StartPaymentCommand request, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;

        var booking = await db.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.Id == request.BookingId && b.PlayerId == currentUser.UserId,
                cancellationToken)
            ?? throw new NotFoundException("Booking not found.");

        if (booking.Status != BookingStatus.Pending)
            throw new ConflictException("This booking is not waiting for payment.");

        if (booking.HoldExpiresAtUtc <= now)
            throw new ConflictException("The hold on this slot has expired. Please book again.");

        var session = await gateway.CreateSessionAsync(
            booking.Id, booking.DepositAmount, cancellationToken);

        var payment = Payment.Create(
            booking.Id,
            session.Provider,
            session.ProviderReference,
            PaymentType.Deposit,
            booking.DepositAmount,
            now);

        db.Payments.Add(payment);
        await db.SaveChangesAsync(cancellationToken);

        return new StartPaymentResponse(payment.Id, session.CheckoutUrl);
    }
}
