using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Krampus.Infrastructure.Persistence.AppContext;

namespace Krampus.Application.Query;

public class GetMyProductsQuery : IQuery<ApiResponse<IReadOnlyList<MyProductsDto>>>
{
}

public class GetMyProductsQueryHandler(AppDbContext dbContext, ICurrentUser currentUser) : IQueryHandler<GetMyProductsQuery, ApiResponse<IReadOnlyList<MyProductsDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<MyProductsDto>>> Handle(GetMyProductsQuery query, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var items = await dbContext.Products.AsNoTracking()
        .Where(p => p.SellerId == userId && p.Status != ProductStatus.Archived)
        .OrderByDescending(p => p.CreatedAt)
        .Select(p => new MyProductsDto
        {
            Id = p.Id,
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
        .ToListAsync(ct);
        return ApiResponse<IReadOnlyList<MyProductsDto>>.Ok(items);
    }
}