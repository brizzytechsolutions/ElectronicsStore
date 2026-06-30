using System.Net;
using System.Net.Http.Json;
using ElectronicsStore.Application.DTOs;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace ElectronicsStore.Tests.Integration;

public class ProductsApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductsApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ReturnsPagedResults()
    {
        var response = await _client.GetAsync("/api/products?page=1&pageSize=5");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<ProductDto>>();
        result.Should().NotBeNull();
        result!.Page.Should().Be(1);
        result.PageSize.Should().Be(5);
        result.Items.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetProducts_WithSearch_FiltersByName()
    {
        var response = await _client.GetAsync("/api/products?search=TV&pageSize=50");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<PagedResult<ProductDto>>();
        result!.Items.Should().OnlyContain(p => p.Name.Contains("TV", StringComparison.OrdinalIgnoreCase)
            || p.Sku.Contains("TV", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetCustomer_Returns404_WhenNotFound()
    {
        var response = await _client.GetAsync("/api/customers/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
    }
}
