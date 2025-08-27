namespace OrdersBGService.Models
{
    public class Orders
    {
        public int Id { get; set; }
        public string CustomerEmail { get; set; } = default!;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
