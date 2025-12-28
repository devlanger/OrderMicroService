using Microsoft.AspNetCore.Mvc;
using OrderMicroService.Application.Interfaces;
using OrderMicroService.Application.Mappers;

namespace OrderMicroService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateOrder(CreateOrderRequest request)
    {
        var order = await orderService.CreateOrderAsync(OrderMapper.Map(request));
        return Ok(order);
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        var order =  await orderService.GetOrderByIdAsync(orderId);
        
        if (order != null) 
            return Ok(OrderMapper.Map(order));

        return NotFound();
    }
}