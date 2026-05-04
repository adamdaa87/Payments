namespace payments.Models
{
    public class CreatePaymentRequest
    {
        public int CustomerId { get; set; }
        public string Currency { get; set; } = "SEK";
        public string OrderId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
