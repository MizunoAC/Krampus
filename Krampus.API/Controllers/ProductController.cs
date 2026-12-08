using Krampus.Application.Command;
using Krampus.Application.Query;
using Krampus.cqrs;
using Krampus.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Krampus.API.Controllers
{
    [ApiController]
    [Route("api/v1/Krampus/[controller]")]
    public class ProductController(IDispatcher dispatcher) : ControllerBase
    {
        /// <summary>
        /// Creates a new product for the authenticated seller.
        /// </summary>
        /// <remarks>
        /// The seller is taken from the access token. Rarity and status are sent as text
        /// (for example <c>Epic</c> and <c>Active</c>) and are not case sensitive.
        /// </remarks>
        /// <param name="product">Product data.</param>
        /// <response code="201">Product created. The body contains the new product id.</response>
        /// <response code="400">Invalid data (price, stock, category, rarity or status).</response>
        /// <response code="401">Missing or invalid access token.</response>
        /// <response code="403">The user is not a seller or admin.</response>
        [Authorize(Roles = "Seller,Admin")]
        [HttpPost]
        [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddProduct(ProductDto product)
        {
            var result = await dispatcher.Send(new NewProductCommand(product));
            return Ok(result);
        }

        /// <summary>
        /// Partially updates a product.
        /// </summary>
        /// <remarks>
        /// Only the fields included in the body are modified; omitted fields keep their current value.
        /// A seller can only update their own products.
        /// </remarks>
        /// <param name="productId">Id of the product to update.</param>
        /// <param name="product">Fields to modify.</param>
        /// <response code="200">Product updated.</response>
        /// <response code="400">Invalid data, or no fields to update.</response>
        /// <response code="401">Missing or invalid access token.</response>
        /// <response code="403">The user is not a seller or admin.</response>
        /// <response code="404">Product not found, or it belongs to another seller.</response>
        [Authorize(Roles = "Seller,Admin")]
        [HttpPatch("{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProduct(Guid productId, ProductDto product)
        {
            var result = await dispatcher.Send(new UpdateProductCommand(product, productId));
            return Ok(result);
        }

        /// <summary>
        /// Deletes a product (logical deletion).
        /// </summary>
        /// <remarks>
        /// The product is archived, not removed from the database, so past orders keep their history.
        /// Archived products no longer appear in the catalog. A seller can only delete their own products.
        /// </remarks>
        /// <param name="productId">Id of the product to delete.</param>
        /// <response code="200">Product deleted.</response>
        /// <response code="401">Missing or invalid access token.</response>
        /// <response code="403">The user is not a seller or admin.</response>
        /// <response code="404">Product not found, or it belongs to another seller.</response>
        [Authorize(Roles = "Seller,Admin")]
        [HttpDelete("{productId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(Guid productId)
        {
            var result = await dispatcher.Send(new DeleteProductCommand(productId));
            return Ok(result);
        }

        /// <summary>
        /// Gets the products of the authenticated seller.
        /// </summary>
        /// <remarks>
        /// Includes drafts, active and paused products. Deleted (archived) products are not returned.
        /// Returns an empty list if the seller has no products yet.
        /// </remarks>
        /// <response code="200">List of the seller's products.</response>
        /// <response code="401">Missing or invalid access token.</response>
        /// <response code="403">The user is not a seller or admin.</response>
        [Authorize(Roles = "Seller,Admin")]
        [HttpGet("seller/my-products")]
        [ProducesResponseType<IReadOnlyList<MyProductsDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyProducts()
        {
            var result = await dispatcher.Query(new GetMyProductsQuery());
            return Ok(result);
        }

        /// <summary>
        /// Gets the product catalog.
        /// </summary>
        /// <remarks>
        /// Returns only active products. Requires authentication.
        /// </remarks>
        /// <response code="200">List of active products.</response>
        /// <response code="401">Missing or invalid access token.</response>
        [Authorize]
        [HttpGet("products")]
        [ProducesResponseType<IReadOnlyList<ProductDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProducts()
        {
            var result = await dispatcher.Query(new GetProductsQuery());
            return Ok(result);
        }

        /// <summary>
        /// Gets the active products of a specific seller.
        /// </summary>
        /// <param name="sellerId">Id of the seller.</param>
        /// <response code="200">List of the seller's active products (empty if there are none).</response>
        /// <response code="401">Missing or invalid access token.</response>
        [Authorize]
        [HttpGet("seller/{sellerId}")]
        [ProducesResponseType<IReadOnlyList<ProductDto>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProductsBySeller(Guid sellerId)
        {
            var result = await dispatcher.Query(new GetProductsBySellerQuery(sellerId));
            return Ok(result);
        }

        /// <summary>
        /// Gets the detail of a product that belongs to a specific seller.
        /// </summary>
        /// <param name="sellerId">Id of the seller.</param>
        /// <param name="productId">Id of the product.</param>
        /// <response code="200">Product detail.</response>
        /// <response code="401">Missing or invalid access token.</response>
        /// <response code="404">Product not found for that seller.</response>
        [Authorize]
        [HttpGet("seller/{sellerId}/products/{productId}")]
        [ProducesResponseType<ProductDto>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetProductBySellerAndId(Guid sellerId, Guid productId)
        {
            var result = await dispatcher.Query(new GetProductByIdQuery(productId, sellerId));
            return Ok(result);
        }
    }
}