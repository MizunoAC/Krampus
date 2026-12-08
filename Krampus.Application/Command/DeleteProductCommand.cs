using Krampus.Application.Exceptions;
using Krampus.cqrs;
using Krampus.Domain.Enums;
using Krampus.Domain.Repository;

namespace Krampus.Application.Command;

public class DeleteProductCommand(Guid ProductId) : ICommand<ApiResponse>
{
    public Guid ProductId { get; } = ProductId;
}

public class DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork uow) : ICommandHandler<DeleteProductCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetProductByIdAsync(command.ProductId, cancellationToken);
        if (product == null)
            return ApiResponse.NotFound("Product not found.");

        if (product.Status == ProductStatus.Archived)
            return ApiResponse.BadRequest("Product is already deleted.");

        product.Status = ProductStatus.Archived;
        product.StockQuantity = 0;
        product.UpdatedAt = DateTime.UtcNow;

        await uow.SaveChangesAsync(cancellationToken);

        return new ApiResponse(200, "Product deleted successfully.");
    }
}