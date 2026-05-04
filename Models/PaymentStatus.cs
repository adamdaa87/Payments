namespace payments.Models
{
    public enum PaymentStatus
    {
        Pending,
        Authorized,
        Paid,
        Failed,
        Refunded,
        Cancelled
    }
}
