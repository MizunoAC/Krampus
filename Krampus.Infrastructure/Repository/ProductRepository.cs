using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.Enums;
using Krampus.Domain.Repository;
using Krampus.Infrastructure.Persistence.AppContext;
using Microsoft.EntityFrameworkCore;

namespace Krampus.Infrastructure.Repository;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public void AddNewProduct(Product product)
    {
        db.Products.Add(product);
    }

    public bool ProductExists(Guid productId, CancellationToken ct = default)
    {
        return db.Products.Any(p => p.Id == productId);
    }

    public async Task<Product> GetProductByIdAsync(Guid productId, CancellationToken ct = default)
    {
        return await db.Products.FirstOrDefaultAsync(p => p.Id == productId, ct);
    }
}