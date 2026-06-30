using ElectronicsStore.Application.DTOs;
using ElectronicsStore.Application.Interfaces;
using ElectronicsStore.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ElectronicsStore.Application.Services;

public sealed class CustomerService(IApplicationDbContext db) : ICustomerService
{
    public async Task<CustomerDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        return customer is null
            ? null
            : new CustomerDto(customer.Id, customer.Name, customer.Email, customer.CreatedAt);
    }
}
