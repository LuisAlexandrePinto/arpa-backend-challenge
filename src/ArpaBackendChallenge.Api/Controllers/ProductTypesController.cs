using ArpaBackendChallenge.Api.Contracts.ProductTypes;
using ArpaBackendChallenge.Application.ProductTypes.Commands;
using ArpaBackendChallenge.Application.ProductTypes.DTOs;
using ArpaBackendChallenge.Application.ProductTypes.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArpaBackendChallenge.Api.Controllers
{    
    [ApiController]
    [Route("api/product-types")]
    [Produces("application/json")]
    public class ProductTypesController(ISender sender) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<ProductTypeResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ProductTypeResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetProductTypes(), cancellationToken);
            return Ok(result);
        }
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductTypeResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var result = await sender.Send(new GetProductTypeById(id), cancellationToken);
            return Ok(result);
        }
        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ProductTypeResponse>> Create([FromBody] CreateProductTypeRequest request, CancellationToken cancellationToken)
        {
            var created = await sender.Send(new CreateProductType(request.DisplayName, request.CodeName), cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        [Authorize]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ProductTypeResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductTypeResponse>> Update(int id, [FromBody] UpdateProductTypeRequest request, CancellationToken cancellationToken)
        {
            var updated = await sender.Send(new UpdateProductType(id, request.DisplayName, request.CodeName), cancellationToken);
            return Ok(updated);
        }
        [Authorize]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]        
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteProductType(id), cancellationToken);
            return NoContent();
        }
        
    }
}
