using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Application.Services;

public sealed class ProductService(IApplicationDbContext db) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetProductsAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term) || p.Sku.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Sku, p.UnitPrice))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductDto>(items, page, pageSize, totalCount);
    }
}
