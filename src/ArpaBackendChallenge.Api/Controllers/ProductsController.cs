using System.Diagnostics.CodeAnalysis;
using ArpaBackendChallenge.Api.Contracts.Products;
using ArpaBackendChallenge.Application.Common.Models;
using ArpaBackendChallenge.Application.Products.Commands;
using ArpaBackendChallenge.Application.Products.DTOs;
using ArpaBackendChallenge.Application.Products.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArpaBackendChallenge.Api.Controllers
{    
    [ApiController]
    [Route("api/products")]
    [Produces("application/json")]
    public class ProductsController(ISender sender) : ControllerBase
    {
        // Public endpoint: lists products with optional name filtering and pagination.
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedList<ProductResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PaginatedList<ProductResponse>>> GetAll(
            [FromQuery] string? name,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken =  default)
        {
            var result = await sender.Send(new GetProducts(name, pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        // Public endpoint: retrieves a single product by its ID.
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetProductById(id), cancellationToken);
            return Ok(result);
        }

        // Protected endpoint: creates a new product and returns 201 Created with its Location URI.
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest request, CancellationToken cancellationToken)
        {
            var created = await sender.Send(new CreateProduct(
                request.DisplayName,
                request.CodeName,
                request.Price,
                request.Description,
                request.Tags,
                request.ProductTypeId),
            cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        // Protected endpoint: updates an existing product by its ID.
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductResponse>> Update(int id, [FromBody] UpdateProductRequest request, CancellationToken cancellationToken)
        {
            var updated = await sender.Send(new UpdateProduct(
                id,
                request.DisplayName,
                request.CodeName,
                request.Price,
                request.Description,
                request.Tags,
                request.ProductTypeId),
            cancellationToken);

            return Ok(updated);
        }
        
        // Protected endpoint: deletes a product by its ID and returns 204 No Content.
        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteProduct(id), cancellationToken);
            return NoContent();
        }
    }
}
