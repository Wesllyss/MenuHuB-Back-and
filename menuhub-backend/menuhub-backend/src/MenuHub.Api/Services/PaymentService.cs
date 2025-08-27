using MenuHub.Api.Domain;

namespace MenuHub.Api.Services;

public class PaymentService
{
    public Task<PaymentStatus> ProcessAsync(PaymentMethod method, decimal amount, decimal orderTotal)
    {
        var status = amount >= orderTotal ? PaymentStatus.Approved : PaymentStatus.Declined;
        return Task.FromResult(status);
    }
}
