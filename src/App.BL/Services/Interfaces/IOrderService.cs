using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities;

namespace App.BL.Services.Interfaces
{
    public interface IOrderService
    {
        public List<Order> GetOrders();
        public Order GetOrderById(Guid id);
        public void CreateOrder(Order order);
        public void UpdateOrder(Guid id, Order order);
        public void DeleteOrder(Guid id);
    }
}
