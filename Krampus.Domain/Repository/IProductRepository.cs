using Krampus.Domain.Entities;

namespace Krampus.Domain.Repository;

public interface IProductRepository
{
    void AddNewProduct(Product product);
    bool ProductExists(Guid productId, CancellationToken ct = default);
    Task<Product> GetProductByIdAsync(Guid productId, CancellationToken ct = default);
}