namespace Krampus.Domain.Dto
{
    public class MyProductsDto
    {
        public Guid Id { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? CurrencyCode { get; set; } = "USD";
        public int StockQuantity { get; set; }
        public string? Rarity { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}