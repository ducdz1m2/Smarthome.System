namespace Smarthome.Application.Services.Catalog;

public interface IProductImageService
{
    Task<bool> AddProductImageAsync(int productId, string imageUrl);
}
