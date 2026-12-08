namespace Krampus.Domain.Entities;

public class Orders
{
    public Guid Id { get; set; }
    public int OrderNumber { get; set; }
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdateAt { get; set; }
    public DateTime PaidAt { get; set; }
    public byte[] RowVersion { get; set; } = null!;

    public User Buyer { get; set; } = null!;  
    public User Seller { get; set; } = null!;
}