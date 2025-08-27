namespace OrdersBGService.Models
{
    public class PlaceOrderItemDto
    {
        public string ProductName { get; set; } = default!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
