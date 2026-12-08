namespace Krampus.Domain.Dto;

public class OrderDto
{
    public Guid BuyerId { get; set; }
    public Guid SellerId { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public string CurrencyCode { get; set; } = null!;
    public string Notes { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
    public string PaidAt { get; set; } = null!;
}