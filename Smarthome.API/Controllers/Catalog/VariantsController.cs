using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smarthome.Application.DTOs.Catalog.Variants;
using Smarthome.Application.Services.Catalog.Variants;

namespace Smarthome.API.Controllers.Catalog;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class VariantsController : ControllerBase
{
    private readonly IVariantService _variantService;
    private readonly ILogger<VariantsController> _logger;

    public VariantsController(IVariantService variantService, ILogger<VariantsController> logger)
    {
        _variantService = variantService;
        _logger = logger;
    }

    #region Variant Attributes

    [HttpGet("attributes")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<VariantAttributeDto>>> GetAllAttributes()
    {
        var attributes = await _variantService.GetAllAttributesAsync();
        return Ok(attributes);
    }

    [HttpGet("attributes/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<VariantAttributeDto>> GetAttributeById(int id)
    {
        var attribute = await _variantService.GetAttributeByIdAsync(id);
        if (attribute == null) return NotFound();
        return Ok(attribute);
    }

    [HttpPost("attributes")]
    public async Task<ActionResult<VariantAttributeDto>> CreateAttribute(CreateVariantAttributeDto dto)
    {
        try
        {
            var attribute = await _variantService.CreateAttributeAsync(dto);
            return CreatedAtAction(nameof(GetAttributeById), new { id = attribute.Id }, attribute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating variant attribute");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("attributes/{id}")]
    public async Task<IActionResult> UpdateAttribute(int id, UpdateVariantAttributeDto dto)
    {
        try
        {
            var result = await _variantService.UpdateAttributeAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating variant attribute");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("attributes/{id}")]
    public async Task<IActionResult> DeleteAttribute(int id)
    {
        try
        {
            var result = await _variantService.DeleteAttributeAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting variant attribute");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    #endregion

    #region Variant Values

    [HttpGet("attributes/{attributeId}/values")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<VariantValueDto>>> GetValuesByAttribute(int attributeId)
    {
        var values = await _variantService.GetValuesByAttributeIdAsync(attributeId);
        return Ok(values);
    }

    [HttpGet("values/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<VariantValueDto>> GetValueById(int id)
    {
        var value = await _variantService.GetValueByIdAsync(id);
        if (value == null) return NotFound();
        return Ok(value);
    }

    [HttpPost("values")]
    public async Task<ActionResult<VariantValueDto>> CreateValue(CreateVariantValueDto dto)
    {
        try
        {
            var value = await _variantService.CreateValueAsync(dto);
            return CreatedAtAction(nameof(GetValueById), new { id = value.Id }, value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating variant value");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("values/{id}")]
    public async Task<IActionResult> UpdateValue(int id, UpdateVariantValueDto dto)
    {
        try
        {
            var result = await _variantService.UpdateValueAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating variant value");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("values/{id}")]
    public async Task<IActionResult> DeleteValue(int id)
    {
        try
        {
            var result = await _variantService.DeleteValueAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting variant value");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    #endregion

    #region Product Variants

    [HttpGet("products/{productId}/variants")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<ProductVariantDto>>> GetVariantsByProduct(int productId)
    {
        var variants = await _variantService.GetVariantsByProductIdAsync(productId);
        return Ok(variants);
    }

    [HttpGet("product-variants/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductVariantDto>> GetVariantById(int id)
    {
        var variant = await _variantService.GetVariantByIdAsync(id);
        if (variant == null) return NotFound();
        return Ok(variant);
    }

    [HttpGet("by-sku/{sku}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductVariantDto>> GetVariantBySku(string sku)
    {
        var variant = await _variantService.GetVariantBySkuAsync(sku);
        if (variant == null) return NotFound();
        return Ok(variant);
    }

    [HttpPost("product-variants")]
    public async Task<ActionResult<ProductVariantDto>> CreateProductVariant(CreateProductVariantDto dto)
    {
        try
        {
            var variant = await _variantService.CreateProductVariantAsync(dto);
            return CreatedAtAction(nameof(GetVariantById), new { id = variant.Id }, variant);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product variant");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("product-variants/{id}")]
    public async Task<IActionResult> UpdateProductVariant(int id, UpdateProductVariantDto dto)
    {
        try
        {
            var result = await _variantService.UpdateProductVariantAsync(id, dto);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product variant");
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("product-variants/{id}")]
    public async Task<IActionResult> DeleteProductVariant(int id)
    {
        try
        {
            var result = await _variantService.DeleteProductVariantAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product variant");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPost("product-variants/{id}/toggle-status")]
    public async Task<IActionResult> ToggleVariantStatus(int id)
    {
        try
        {
            var result = await _variantService.ToggleVariantStatusAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error toggling variant status");
            return StatusCode(500, new { message = ex.Message });
        }
    }

    #endregion
}
