using Home_Fashion.Dto;
using Home_Fashion.Models;
using Home_Fashion.Repositories;
using Home_Fashion.Services;
using Microsoft.AspNetCore.Mvc;

namespace Home_Fashion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : Controller
    {
        private readonly IorderService _OrderServices ;
        public OrderController(IorderService iorderService)
        {
            _OrderServices = iorderService;
        }
        [HttpGet]
        [Route("orders")]
        public IActionResult GetOrders()
        {

            return Ok(_OrderServices.GetOrders());
        }
        [HttpGet]
        [Route("ordersDto")]
        public IActionResult GetOrdersDto()
        {

            return Ok(_OrderServices.GetOrdersDto());
        }
        [HttpPost]
        public IActionResult addOrderDto([FromBody]  orderDto order)
        {
            _OrderServices.addOrderDto(order);
            return Ok("successs to add new order");
        }
    }
}
