using Smarthome.Application.DTOs.Catalog.Variants;

namespace Smarthome.Application.Services.Catalog.Variants;

public interface IVariantService
{
    // Variant Attribute Management
    Task<IEnumerable<VariantAttributeDto>> GetAllAttributesAsync();
    Task<VariantAttributeDto?> GetAttributeByIdAsync(int id);
    Task<VariantAttributeDto> CreateAttributeAsync(CreateVariantAttributeDto dto);
    Task<bool> UpdateAttributeAsync(int id, UpdateVariantAttributeDto dto);
    Task<bool> DeleteAttributeAsync(int id);

    // Variant Value Management
    Task<IEnumerable<VariantValueDto>> GetValuesByAttributeIdAsync(int attributeId);
    Task<VariantValueDto?> GetValueByIdAsync(int id);
    Task<VariantValueDto> CreateValueAsync(CreateVariantValueDto dto);
    Task<bool> UpdateValueAsync(int id, UpdateVariantValueDto dto);
    Task<bool> DeleteValueAsync(int id);

    // Product Variant Management
    Task<IEnumerable<ProductVariantDto>> GetVariantsByProductIdAsync(int productId);
    Task<ProductVariantDto?> GetVariantByIdAsync(int id);
    Task<ProductVariantDto?> GetVariantBySkuAsync(string sku);
    Task<ProductVariantDto> CreateProductVariantAsync(CreateProductVariantDto dto);
    Task<bool> UpdateProductVariantAsync(int id, UpdateProductVariantDto dto);
    Task<bool> DeleteProductVariantAsync(int id);
    Task<bool> ToggleVariantStatusAsync(int id);

    // Utility
    Task<bool> ValidateVariantValuesAsync(List<int> valueIds);
    Task<decimal?> GetVariantPriceAsync(int variantId);
}
