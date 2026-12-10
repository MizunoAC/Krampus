using Krampus.Application.Contracts;
using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Krampus.Domain.Entities;
using Krampus.Domain.Enums;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class NewProductCommand(ProductDto product) : ICommand<ApiResponse>
{
    public ProductDto Product = product;
}

public class NewProductCommandHandler(IProductRepository productRepository, ICurrentUser currentUser, IUnitOfWork uow) : ICommandHandler<NewProductCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(NewProductCommand command, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId;
        if (!Enum.TryParse<ProductRarity>(command.Product.Rarity, ignoreCase: true, out var rarity))
            return ApiResponse.BadRequest("Invalid rarity.");

        if (!Enum.TryParse<ProductStatus>(command.Product.Status, ignoreCase: true, out var status))
            return ApiResponse.BadRequest("Invalid status.");

        var product = new Product
        {
            Name = command.Product.Name,
            Description = command.Product.Description,
            Price = command.Product.Price,
            CategoryId = command.Product.CategoryId,
            SellerId = user,
            CurrencyCode = command.Product.CurrencyCode,
            StockQuantity = command.Product.StockQuantity,
            Rarity = rarity,
            Status = status,
            UpdatedAt = null
        };

        productRepository.AddNewProduct(product);
        await uow.SaveChangesAsync(cancellationToken);

        return new ApiResponse(200, "");
    }
}
