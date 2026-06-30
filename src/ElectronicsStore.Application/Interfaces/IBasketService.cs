using ElectronicsStore.Application.DTOs;

namespace ElectronicsStore.Application.Interfaces;

public interface IBasketService
{
    Task<BasketDto> GetBasketAsync(int customerId, CancellationToken cancellationToken = default);
    Task<BasketDto> UpsertItemAsync(int customerId, AddBasketItemRequest request, CancellationToken cancellationToken = default);
}
