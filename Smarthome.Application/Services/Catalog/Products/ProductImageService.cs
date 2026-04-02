using Smarthome.Domain.Entities.Catalog;
using Smarthome.Domain.Interfaces;

namespace Smarthome.Application.Services.Catalog;

public class ProductImageService : IProductImageService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductImageService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> AddProductImageAsync(int productId, string imageUrl)
    {
        var newImage = new ProductImage
        {
            ProductId = productId,
            ImageUrl = imageUrl,
            IsDefault = false,
            SortOrder = 1,
        };
        await _unitOfWork.Repository<ProductImage>().AddAsync(newImage);
        await _unitOfWork.CompleteAsync();
        return true;
    }
}
