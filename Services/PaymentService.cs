using payments.Models;
namespace payments.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly List<Payment> _payments = new();
        private int _nextId = 1;

        public Task<PaymentResponse> CreatePaymentAsync(CreatePaymentRequest request)
        {
            var payment = new Payment
            {
                Id = _nextId++,
                CustomerId = request.CustomerId,
                Amount = request.Amount,
                Currency = request.Currency,
                OrderId = request.OrderId,
                Status = PaymentStatus.Pending,
                CreatedAt = DateTime.Now
            };
            _payments.Add(payment);
            return Task.FromResult(MapToResponse(payment));
        }

        public Task<PaymentResponse> GetPaymentAsync(int paymentId)
        {       
            var payment = _payments.FirstOrDefault(p => p.Id == paymentId);
            return Task.FromResult(payment != null ? MapToResponse(payment) : null);
        }

        public Task<List<PaymentResponse>> GetAllPaymentsAsync()
        {
            var responses = _payments.Select(MapToResponse).ToList();
            return Task.FromResult(responses);
        }

        private PaymentResponse MapToResponse(Payment payment)
        {
            return new PaymentResponse
            {
                Id = payment.Id,
                CustomerId = payment.CustomerId,
                Amount = payment.Amount,
                Currency = payment.Currency,
                OrderId = payment.OrderId,
                Status = payment.Status,
                CreatedAt = payment.CreatedAt
            };
        }
    }
}
