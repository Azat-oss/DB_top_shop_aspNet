namespace DB_top_shop_aspNet.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public int ClientId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Навигационные свойства — ОБЯЗАТЕЛЬНО публичные
        public Client Client { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
