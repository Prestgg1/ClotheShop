using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Exceptions;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repositories.Interfaces;

namespace App.BL.Services.Concretes
{
    public class OrderService : IOrderService
    {
        private readonly IRepostory<Order> _repostory;
        public OrderService(IRepostory<Order> repostory)
        {
            _repostory = repostory;


        }
        public void CreateOrder(OrderDto orderDto)
        {
            
            var order = new Order
            {
                Id = Guid.NewGuid(),
               Count = orderDto.Count,
                ProductId = orderDto.ProductId,
                CreateOn = DateTime.Now,
                UpdateOn = DateTime.Now,
                IsActive = true,
                IsDeleted = false
            };
      
            _repostory.Create(order);
            _repostory.Save();
        }

        public void DeleteOrder(Guid id)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new NotFoundException<Order>();
            }
            _repostory.Delete(model);

            _repostory.Save();
        }

        public OrderDto GetOrderById(Guid id)
        {
            var order = _repostory.GetById(id);
            if (order is null)
            {
                throw new NotFoundException<Order>();
            }
            return new OrderDto
            {
                Count = order.Count
            };
        }

        public List<OrderDto> GetOrders()
        {
            var orders = _repostory.GetAll().ToList();
            return orders.Select(c => new OrderDto
            {
                Count = c.Count,
            }).ToList(); ;
        }

        public void UpdateOrder(Guid id, OrderDto product)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new NotFoundException<Order>();
            }
            model.Count = product.Count;
            _repostory.Save();
        }
    }
}
