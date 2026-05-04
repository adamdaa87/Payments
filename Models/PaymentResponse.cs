namespace payments.Models
{
    public class PaymentResponse
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "SEK";
        public string OrderId { get; set; } = string.Empty;
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
