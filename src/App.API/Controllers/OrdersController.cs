using App.BL.Services.Concretes;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public OrdersController(IOrderService orderService)
        {

             _orderService = orderService;
        }



        [HttpGet]
        public IActionResult GetAll()
        {

            return Ok(_orderService.GetOrders());
        }
        [HttpGet("GetById")]
        public IActionResult GetById(Guid id)
        {
            return Ok(_orderService.GetOrderById(id));

        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            _orderService.CreateOrder(order);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Guid id, Order order)
        {
            _orderService.UpdateOrder(id, order);
            return Ok();
        }

        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            _orderService.DeleteOrder(id);
            return Ok();
        }
    }
}
