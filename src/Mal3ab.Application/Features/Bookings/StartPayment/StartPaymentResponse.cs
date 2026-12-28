namespace Mal3ab.Application.Features.Bookings.StartPayment;

public record StartPaymentResponse(Guid PaymentId, string CheckoutUrl);
