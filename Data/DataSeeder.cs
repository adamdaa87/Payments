using payments.Models;
using payments.Services;

namespace payments.Data
{
    public static class DataSeeder
    {
        public static void SeedPayments(IServiceProvider services)
        {
            var paymentService = services.GetRequiredService<IPaymentService>();

            paymentService.CreatePaymentAsync(new CreatePaymentRequest
            {
                CustomerId = 101,
                Amount = 250.00m,
                Currency = "SEK",
                OrderId = "ORD-001"
            }).Wait();

            paymentService.CreatePaymentAsync(new CreatePaymentRequest
            {
                CustomerId = 102,
                Amount = 499.99m,
                Currency = "SEK",
                OrderId = "ORD-002"
            }).Wait();

            paymentService.CreatePaymentAsync(new CreatePaymentRequest
            {
                CustomerId = 103,
                Amount = 150.50m,
                Currency = "EUR",
                OrderId = "ORD-003"
            }).Wait();
        }
    }
}
