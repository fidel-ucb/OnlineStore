using Microsoft.AspNetCore.Mvc;
using OnlineStore.Api.Abstractions;
using OnlineStore.Api.Contracts;
using OnlineStore.Api.Domain;
using OnlineStore.Api.Orders;

namespace OnlineStore.Api.Controllers;

/// <summary>Cliente de Facade que recibe compras y presenta los pedidos registrados.</summary>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(OrderFacade facade, ISalesRegister register) : ControllerBase
{
    [HttpPost]
    public IActionResult PlaceOrder([FromBody] OrderRequest request)
    {
        var quantities = new Dictionary<int, int>();
        foreach (var item in request.Items)
        {
            if (item is null || item.ProductId <= 0)
                throw new ArgumentException("Cada línea debe indicar un producto con identificador positivo.");

            Product.ValidateQuantity(item.Quantity);
            quantities[item.ProductId] = checked(quantities.GetValueOrDefault(item.ProductId) + item.Quantity);
        }

        var order = facade.PlaceOrder(request.CustomerEmail, quantities);
        return StatusCode(StatusCodes.Status201Created, OrderResponse(order, "Pedido realizado correctamente."));
    }

    [HttpGet]
    public IActionResult GetOrders() => Ok(register.GetOrders().Select(order => OrderResponse(order)));

    private static object OrderResponse(Order order, string? message = null) => new
    {
        message,
        order.Id,
        order.CustomerEmail,
        order.Date,
        items = order.Items.Select(item => new
        {
            productId = item.Product.Id,
            productName = item.Product.Name,
            item.Quantity,
            item.UnitPrice,
            subtotal = item.GetSubtotal()
        }),
        total = order.GetTotal()
    };
}
