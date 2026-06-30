using ElectronicsStore.Application.Interfaces;
using ElectronicsStore.Application.Services;
using ElectronicsStore.Application.Validators;
using ElectronicsStore.Domain.Policies;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ElectronicsStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IBulkDiscountPolicy, BulkDiscountPolicy>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IBasketService, BasketService>();
        services.AddValidatorsFromAssemblyContaining<AddBasketItemRequestValidator>();
        return services;
    }
}
