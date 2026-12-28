namespace Mal3ab.Application.Common.Interfaces;

public record PaymentSession(string Provider, string ProviderReference, string CheckoutUrl);

public interface IPaymentGateway
{
    Task<PaymentSession> CreateSessionAsync(
        Guid bookingId, decimal amount, CancellationToken cancellationToken = default);
}
