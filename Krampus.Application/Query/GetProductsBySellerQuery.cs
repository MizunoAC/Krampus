using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Enums;
using Krampus.Infrastructure.Persistence.AppContext;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Application.Query;

public class GetProductsBySellerQuery(Guid sellerId) : IQuery<ApiResponse<IReadOnlyList<ProductDto>>>
{
    public Guid SellerId { get; } = sellerId;
}

public class GetProductsBySellerQueryHandler(AppDbContext dbContext) : IQueryHandler<GetProductsBySellerQuery, ApiResponse<IReadOnlyList<ProductDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<ProductDto>>> Handle(GetProductsBySellerQuery query, CancellationToken cancellationToken)
    {
        var items = await dbContext.Products.AsNoTracking()
            .Where(p => p.SellerId == query.SellerId && p.Status != ProductStatus.Archived)
            .OrderByDescending(p => p.CreatedAt)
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
            .ToListAsync(cancellationToken);

        return ApiResponse<IReadOnlyList<ProductDto>>.Ok(items);
    }
}