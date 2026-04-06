using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repostories.Interfaces;

namespace App.BL.Services.Concretes
{
    public   class OrderService:IOrderService
    {
        private readonly IRepostory<Order> _repostory;
        public OrderService(IRepostory<Order> repostory)
        {
            _repostory = repostory;

        }

        public void CreateOrder(Order order)
        {
            _repostory.Create(order);
            _repostory.Save();
        }

        public void DeleteOrder(Guid id)
        {
           var model=_repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            _repostory.Delete(model);
        }   

        public Order GetOrderById(Guid id)
        {
            return _repostory.GetById(id);
        }

        public List<Order> GetOrders()
        {
            return _repostory.GetAll().ToList();
        }

        public void UpdateOrder(Guid id, Order order)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            model.Count = order.Count;
            _repostory.Save();
        }
    }
}
