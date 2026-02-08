namespace ProjetWeb.Controllers;

using Microsoft.AspNetCore.Mvc;
using ProjetWeb.Services;
using System.ComponentModel.DataAnnotations;


[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _service.GetByIdAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpGet("expensive")]
    public async Task<IActionResult> GetExpensive([FromQuery] decimal minPrice) =>
        Ok(await _service.GetMoreExpensiveThanAsync(minPrice));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var product = await _service.CreateAsync(req.Name, req.Price, req.SupplierId, req.RawMaterialId);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromQuery] decimal newPrice)
    {
        if (newPrice < 0.01m || newPrice > 1000000m)
            return BadRequest("Le prix doit être entre 0.01 et 1,000,000");

        var ok = await _service.UpdatePriceAsync(id, newPrice);
        return ok ? NoContent() : NotFound();
    }

    // BONUS routes demandées
    [HttpGet("by-supplier/{supplierId:int}")]
    public async Task<IActionResult> BySupplier(int supplierId) =>
        Ok(await _service.GetBySupplierIdAsync(supplierId));

    [HttpGet("by-rawmaterial/{rawMaterialId:int}")]
    public async Task<IActionResult> ByRawMaterial(int rawMaterialId) =>
        Ok(await _service.GetByRawMaterialIdAsync(rawMaterialId));

    public class CreateProductRequest
    {
        [Required, MinLength(1)]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        public int? SupplierId { get; set; }
        public int? RawMaterialId { get; set; }
    }
}
