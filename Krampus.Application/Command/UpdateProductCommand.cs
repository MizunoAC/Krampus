using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.Enums;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class UpdateProductCommand(ProductDto product, Guid productId) : ICommand<ApiResponse>
{
    public ProductDto Product { get; } = product;
    public Guid ProductId { get; } = productId;
}

public class UpdateProductCommandHandler(IProductRepository productRepository, IUnitOfWork uow) : ICommandHandler<UpdateProductCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetProductByIdAsync(command.ProductId, cancellationToken);

        if (product == null)
            return ApiResponse.NotFound("Product not found.");

        if (!Enum.TryParse<ProductRarity>(command.Product.Rarity, ignoreCase: true, out var rarity))
            return ApiResponse.BadRequest("Invalid rarity.");

        if (!Enum.TryParse<ProductStatus>(command.Product.Status, ignoreCase: true, out var status))
            return ApiResponse.BadRequest("Invalid status.");

        product.Name = string.IsNullOrEmpty(command.Product.Name) ? product.Name : command.Product.Name;
        product.Description = string.IsNullOrEmpty(command.Product.Description) ? product.Description : command.Product.Description;
        product.Price = command.Product.Price == 0 ? product.Price : command.Product.Price;
        product.CategoryId = command.Product.CategoryId == 0 ? product.CategoryId : command.Product.CategoryId;
        product.CurrencyCode = string.IsNullOrEmpty(command.Product.CurrencyCode) ? product.CurrencyCode : command.Product.CurrencyCode;
        product.StockQuantity = command.Product.StockQuantity == 0 ? product.StockQuantity : command.Product.StockQuantity;
        product.Rarity = rarity;
        product.Status = status;

        if (uow.HasChanges())
            product.UpdatedAt = DateTime.UtcNow;

        await uow.SaveChangesAsync(cancellationToken);
        return new ApiResponse(200, "Product updated successfully.");
    }
}