using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Northwind.Core.IRepositories
{
    public interface IOrderDetailsRepository
    {

        void AddToCart(OrderDetail orderDetail);
        void EditOrderDetailInCart(OrderDetail orderDetail);
        void DeleteOrderDetailFromCart(OrderDetail orderDetail);
        void AddOrdersDetails(Order order);
        public decimal CalculateSubtotal(List<OrderDetail> orderDetails);
        
        IEnumerable<OrderDetail> GetOrderDetailsList();
    }
}
