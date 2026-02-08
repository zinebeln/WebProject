namespace ProjetWeb.Controllers;

using Microsoft.AspNetCore.Mvc;
using ProjetWeb.Services;
using System.ComponentModel.DataAnnotations;



[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _service;
    public SuppliersController(ISupplierService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var s = await _service.GetByIdAsync(id);
        return s == null ? NotFound() : Ok(s);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var s = await _service.CreateAsync(req.Name);
        return CreatedAtAction(nameof(GetById), new { id = s.Id }, s);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateSupplierRequest req)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var ok = await _service.UpdateAsync(id, req.Name);
        return ok ? NoContent() : NotFound();
    }

    public class CreateSupplierRequest
    {
        [Required, MinLength(1)]
        public string Name { get; set; } = string.Empty;
    }
}

