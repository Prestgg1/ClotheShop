using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;

namespace App.BL.Services.Interfaces
{
    public interface IOrderService
    {
        public List<OrderDto> GetOrders();
        public OrderDto GetOrderById(Guid id);
        public void CreateOrder(OrderDto product);

        public void UpdateOrder(Guid id, OrderDto product);
        public void DeleteOrder(Guid id);
    }
}
