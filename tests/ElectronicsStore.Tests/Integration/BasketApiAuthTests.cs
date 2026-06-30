using System.Net;
using System.Net.Http.Json;
using ElectronicsStore.Api.Authentication;
using ElectronicsStore.Application.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace ElectronicsStore.Tests.Integration;

public class BasketApiAuthTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string ValidApiKey = "test-api-key";
    private readonly HttpClient _client;

    public BasketApiAuthTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PutBasketItem_WithoutApiKey_Returns401()
    {
        var response = await _client.PutAsJsonAsync(
            "/api/customers/1/basket/items",
            new AddBasketItemRequest(1, 5));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutBasketItem_WithInvalidApiKey_Returns401()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/customers/1/basket/items")
        {
            Content = JsonContent.Create(new AddBasketItemRequest(1, 5))
        };
        request.Headers.Add(ApiKeyAuthenticationOptions.DefaultHeaderName, "wrong-key");

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task PutBasketItem_WithValidApiKey_Returns200()
    {
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/customers/1/basket/items")
        {
            Content = JsonContent.Create(new AddBasketItemRequest(1, 5))
        };
        request.Headers.Add(ApiKeyAuthenticationOptions.DefaultHeaderName, ValidApiKey);

        var response = await _client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var basket = await response.Content.ReadFromJsonAsync<BasketDto>();
        basket.Should().NotBeNull();
        basket!.Items.Should().ContainSingle(i => i.ProductId == 1 && i.Quantity == 5);
    }

    [Fact]
    public async Task GetBasket_WithoutApiKey_Returns200()
    {
        var response = await _client.GetAsync("/api/customers/1/basket");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
