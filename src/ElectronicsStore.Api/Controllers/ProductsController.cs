using ElectronicsStore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicsStore.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            return BadRequest(new ProblemDetails { Title = "Page must be at least 1.", Status = 400 });

        if (pageSize is < 1 or > 100)
            return BadRequest(new ProblemDetails { Title = "PageSize must be between 1 and 100.", Status = 400 });

        var result = await productService.GetProductsAsync(page, pageSize, search, cancellationToken);
        return Ok(result);
    }
}
