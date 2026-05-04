using payments.Models;
namespace payments.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request);
        Task<PaymentResponse> GetPaymentAsync(int paymentId);
        Task<List<PaymentResponse>> GetAllPaymentsAsync();
    }
}
