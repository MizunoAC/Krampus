using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Infrastructure.Persistence.AppContext;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Application.Query;

public class GetProductByIdQuery(Guid productId, Guid sellerId) : IQuery<ApiResponse<ProductDto>>
{
    public Guid ProductId { get; } = productId;
    public Guid SellerId { get; } = sellerId;
}

public class GetProductByIdQueryHandler(AppDbContext dbContext) : IQueryHandler<GetProductByIdQuery, ApiResponse<ProductDto>>
{
    public async Task<ApiResponse<ProductDto>> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.AsNoTracking()
            .Where(p => p.Id == query.ProductId && p.SellerId == query.SellerId && p.Status != Domain.Enums.ProductStatus.Archived)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                SellerId = p.SellerId,
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                CurrencyCode = p.CurrencyCode,
                StockQuantity = p.StockQuantity,
                Rarity = p.Rarity.ToString(),
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (product == null)
        {
            return ApiResponse<ProductDto>.NotFound("Product not found.");
        }

        return ApiResponse<ProductDto>.Ok(product);
    }
}