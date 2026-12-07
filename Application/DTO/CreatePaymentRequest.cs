namespace Application.DTOs
{

    public class CreatePaymentRequest
    {
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = string.Empty;
        public int ReservationId { get; set; }
    }

}