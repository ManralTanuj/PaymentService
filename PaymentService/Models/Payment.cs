namespace PaymentService.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public string TransactionId { get; set; } = Guid.NewGuid().ToString();
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "UPI";
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? Remarks { get; set; }
    }
}
