using Microsoft.AspNetCore.Mvc;
using FluxoStockAPI.Application.Services;
using FluxoStockAPI.Domain.Entities;

namespace FluxoStockAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);

        if (product is null)
            return NotFound(new { message = "Produto não encontrado." });

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest(new { message = "O nome do produto é obrigatório." });

        if (product.Price <= 0)
            return BadRequest(new { message = "O preço deve ser maior que zero." });

        if (product.Quantity < 0)
            return BadRequest(new { message = "A quantidade não pode ser negativa." });

        var createdProduct = await _service.CreateAsync(product);

        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, createdProduct);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest(new { message = "O nome do produto é obrigatório." });

        if (product.Price <= 0)
            return BadRequest(new { message = "O preço deve ser maior que zero." });

        if (product.Quantity < 0)
            return BadRequest(new { message = "A quantidade não pode ser negativa." });

        var updated = await _service.UpdateAsync(id, product);

        if (!updated)
            return NotFound(new { message = "Produto não encontrado." });

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Produto não encontrado." });

        return NoContent();
    }
}