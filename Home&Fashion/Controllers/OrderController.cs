using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Services;
using Microsoft.AspNetCore.Mvc;

namespace Home_Fashion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        private readonly orderService _OrderServices = new();
        [HttpGet]
        [Route("orders")]
        public IActionResult GetOrders()
        {

            return Ok(_OrderServices.GetOrders());
        }
        [HttpPost]
        public IActionResult addOrderDto([FromBody]  orderDto order)
        {
            _OrderServices.addOrderDto(order.userId, order.productId, order.qty);
            return Ok("successs to add new order");
        }
    }
}
