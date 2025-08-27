namespace OrdersBGService.Models
{
    public class PlaceOrderRequestDto
    {
        public string CustomerEmail { get; set; } = default!;
        public List<PlaceOrderItemDto> Items { get; set; } = new();
    }
}
