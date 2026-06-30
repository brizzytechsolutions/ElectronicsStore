using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Interfaces;
using ElectronicsStore.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElectronicsStore.Api.Controllers;

[ApiController]
[Route("api/customers/{customerId:int}/basket")]
public class BasketController(IBasketService basketService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBasket(int customerId, CancellationToken cancellationToken)
    {
        var basket = await basketService.GetBasketAsync(customerId, cancellationToken);
        return Ok(basket);
    }

    [HttpPut("items")]
    [Authorize(AuthenticationSchemes = ApiKeyAuthenticationOptions.SchemeName)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertItem(
        int customerId,
        [FromBody] AddBasketItemRequest request,
        CancellationToken cancellationToken)
    {
        var basket = await basketService.UpsertItemAsync(customerId, request, cancellationToken);
        return Ok(basket);
    }
}
