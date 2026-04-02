using Smarthome.Application.DTOs.Catalog;
using Smarthome.Domain.Specifications;

namespace Smarthome.Application.Services.Catalog;

public interface IProductService : IProductQueryService, IProductCommandService, IProductImageService
{
    // This interface combines all product-related operations
    // Implementation delegates to specialized services
}
