using Mal3ab.Application.Common.Interfaces;

namespace Mal3ab.Infrastructure.Payments;


public class FakePaymentGateway : IPaymentGateway
{
    public Task<PaymentSession> CreateSessionAsync(
        Guid bookingId, decimal amount, CancellationToken cancellationToken = default)
    {
        var reference = $"fake_{Guid.NewGuid():N}";
        var url = $"https://fake-pay.example/checkout/{reference}";

        return Task.FromResult(new PaymentSession("fake", reference, url));
    }
}
