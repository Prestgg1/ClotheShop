using App.BL.DTOs;
using App.BL.Exceptions;
using App.BL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        public OrdersController(IOrderService orderService,IProductService productService)
        {

            _orderService = orderService;
            _productService = productService;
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
        public IActionResult Create(OrderDto orderDto)
        {
        
            _orderService.CreateOrder(orderDto);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Guid id, OrderDto order)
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
