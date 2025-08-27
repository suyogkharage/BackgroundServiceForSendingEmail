namespace OrdersBGService.Models
{
    public class PlaceOrderResponseDto
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Message { get; set; } = "Order placed.";
    }
}
