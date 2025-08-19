using Northwind.CoreEntidades.Entidades;
using Northwind.Core.IRepositories;
using System.Collections.Generic;

namespace Northwind.Infrastructure.Repositories
{
    public class OrderDetailsRepository : IOrderDetailsRepository
    {
        private readonly NorthwindContext northwindContext;
        public static List<OrderDetail> orderDetailsList = new List<OrderDetail>();

        public OrderDetailsRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public void AddToCart(OrderDetail orderDetail)
        {
            orderDetailsList.Add(orderDetail);
        }

        public void EditOrderDetailInCart(OrderDetail orderDetailUpdate)
        {
            var detail = orderDetailsList.Find(d => d.ProductId == orderDetailUpdate.ProductId);
            if (detail != null)
            {
                detail.Productname = orderDetailUpdate.Productname;
                detail.UnitPrice = orderDetailUpdate.UnitPrice;
                detail.Quantity = orderDetailUpdate.Quantity;
                detail.Discount = orderDetailUpdate.Discount;
            }
        }

        public void DeleteOrderDetailFromCart(OrderDetail orderDetail)
        {
            orderDetailsList.Remove(orderDetail);
        }

        public void AddOrdersDetails(Order order)
        {
            foreach (var detail in orderDetailsList)
            {
                var orderDetail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = detail.ProductId,
                    UnitPrice = detail.UnitPrice,
                    Quantity = detail.Quantity,
                    Discount = detail.Discount
                };
                northwindContext.Add(orderDetail);
            }
            northwindContext.SaveChanges();
        }

        public decimal CalculateSubtotal(List<OrderDetail> orderDetails)
        {
            decimal subtotal = 0;
            foreach (var detail in orderDetails)
            {
                subtotal += (detail.UnitPrice * detail.Quantity)
                            - (detail.UnitPrice * detail.Quantity) * (decimal)detail.Discount;
            }
            return subtotal;
        }


        public IEnumerable<OrderDetail> GetOrderDetailsList()
        {

            return orderDetailsList.ToList();
            
        }

        
    }
}
