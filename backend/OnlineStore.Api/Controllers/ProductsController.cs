using Microsoft.AspNetCore.Mvc;
using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Contracts;
using OnlineStore.Api.Domain;

namespace OnlineStore.Api.Controllers;

/// <summary>Recibe las consultas, altas y reposiciones del inventario.</summary>
[ApiController]
[Route("api/products")]
public sealed class ProductsController(IInventory inventory) : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts() => Ok(inventory.GetProducts());

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id) => Ok(inventory.GetProduct(id));

    [HttpPost]
    public IActionResult RegisterProduct([FromBody] ProductRequest request)
    {
        var product = new Product(request.Id, request.Name, request.Price, request.Stock);
        inventory.RegisterProduct(product);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPost("{id}/restock")]
    public IActionResult Restock(int id, [FromBody] RestockRequest request) =>
        Ok(inventory.Restock(id, request.Quantity));
}
