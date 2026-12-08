using Krampus.Domain.Enums;

namespace Krampus.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public Guid SellerId { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string CurrencyCode { get; set; } = "USD";
    public int StockQuantity { get; set; }
    public ProductRarity Rarity { get; set; } = ProductRarity.Common;
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    public User Seller { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
