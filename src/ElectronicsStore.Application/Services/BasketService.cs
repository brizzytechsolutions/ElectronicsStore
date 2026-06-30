using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Interfaces;
using ElectronicsStore.Domain.Entities;
using ElectronicsStore.Domain.Exceptions;
using ElectronicsStore.Domain.Policies;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Application.Services;

public sealed class BasketService(
    IApplicationDbContext db,
    IBulkDiscountPolicy discountPolicy) : IBasketService
{
    public async Task<BasketDto> GetBasketAsync(int customerId, CancellationToken cancellationToken = default)
    {
        await EnsureCustomerExistsAsync(customerId, cancellationToken);

        var basket = await db.Baskets
            .AsNoTracking()
            .Include(b => b.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(b => b.CustomerId == customerId, cancellationToken);

        return basket is null
            ? EmptyBasket(customerId)
            : MapBasket(basket);
    }

    public async Task<BasketDto> UpsertItemAsync(
        int customerId,
        AddBasketItemRequest request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCustomerExistsAsync(customerId, cancellationToken);

        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw new NotFoundException($"Product {request.ProductId} was not found.");

        var basket = await db.Baskets
            .Include(b => b.Items)
            .FirstOrDefaultAsync(b => b.CustomerId == customerId, cancellationToken);

        if (basket is null)
        {
            basket = new Basket
            {
                CustomerId = customerId,
                UpdatedAt = DateTime.UtcNow
            };
            db.Baskets.Add(basket);
        }

        var existingItem = basket.Items.FirstOrDefault(i => i.ProductId == request.ProductId);

        if (request.Quantity <= 0)
        {
            if (existingItem is not null)
                basket.Items.Remove(existingItem);
        }
        else
        {
            var discountPercent = discountPolicy.GetDiscountPercent(request.Quantity);
            var lineTotal = discountPolicy.CalculateLineTotal(product.UnitPrice, request.Quantity);

            if (existingItem is null)
            {
                basket.Items.Add(new BasketItem
                {
                    ProductId = product.Id,
                    Quantity = request.Quantity,
                    UnitPrice = product.UnitPrice,
                    DiscountPercent = discountPercent,
                    LineTotal = lineTotal
                });
            }
            else
            {
                existingItem.Quantity = request.Quantity;
                existingItem.UnitPrice = product.UnitPrice;
                existingItem.DiscountPercent = discountPercent;
                existingItem.LineTotal = lineTotal;
            }
        }

        basket.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return await GetBasketAsync(customerId, cancellationToken);
    }

    private async Task EnsureCustomerExistsAsync(int customerId, CancellationToken cancellationToken)
    {
        var exists = await db.Customers.AnyAsync(c => c.Id == customerId, cancellationToken);
        if (!exists)
            throw new NotFoundException($"Customer {customerId} was not found.");
    }

    private static BasketDto EmptyBasket(int customerId) =>
        new(customerId, [], 0m);

    private static BasketDto MapBasket(Basket basket)
    {
        var items = basket.Items
            .OrderBy(i => i.Product.Name)
            .Select(i => new BasketItemDto(
                i.ProductId,
                i.Product.Name,
                i.Product.Sku,
                i.Quantity,
                i.UnitPrice,
                i.DiscountPercent,
                i.LineTotal))
            .ToList();

        var total = items.Sum(i => i.LineTotal);
        return new BasketDto(basket.CustomerId, items, total);
    }
}
