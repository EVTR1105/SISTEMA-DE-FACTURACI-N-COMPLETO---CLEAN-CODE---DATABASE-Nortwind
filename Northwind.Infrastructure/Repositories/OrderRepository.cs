using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Northwind.Application
{
    public class OrderRepository : IOrderRepository
    {
        private readonly NorthwindContext northwindContext;

        public OrderRepository(NorthwindContext northwindContext)
        {
            this.northwindContext = northwindContext;
        }

        public IEnumerable<Order> GetAllOrders()
        {
            return northwindContext.Orders.ToList();
        }

        public Order NewOrder(Order order)
        {
            var newOrder = new Order
            {
                CustomerId = order.CustomerId,
                EmployeeId = order.EmployeeId,
                OrderDate = order.OrderDate,
                RequiredDate = order.RequiredDate,
                ShippedDate = order.ShippedDate,
                ShipName = order.ShipName,
                ShipAddress = order.ShipAddress,
                ShipCity = order.ShipCity,
                ShipRegion = order.ShipRegion,
                ShipPostalCode = order.ShipPostalCode,
                ShipCountry = order.ShipCountry,
                ShipVia = order.ShipVia,
                Freight = order.Freight
            };
            northwindContext.Orders.Add(newOrder);
            northwindContext.SaveChanges();

            return newOrder;
        }

        public void EditOrder(Order orderUpdate)
        {
            var order = northwindContext.Orders.Find(orderUpdate.OrderId);

            order.CustomerId = orderUpdate.CustomerId;
            order.EmployeeId = orderUpdate.EmployeeId;
            order.OrderDate = orderUpdate.OrderDate;
            order.RequiredDate = orderUpdate.RequiredDate;
            order.ShippedDate = orderUpdate.ShippedDate;
            order.ShipName = orderUpdate.ShipName;
            order.ShipAddress = orderUpdate.ShipAddress;
            order.ShipCity = orderUpdate.ShipCity;
            order.ShipRegion = orderUpdate.ShipRegion;
            order.ShipPostalCode = orderUpdate.ShipPostalCode;
            order.ShipCountry = orderUpdate.ShipCountry;
            order.ShipVia = orderUpdate.ShipVia;
            order.Freight = orderUpdate.Freight;

            northwindContext.SaveChanges();
        }

        public void DeleteOrder(int orderId)
        {
            var orderDelete = northwindContext.Orders.Find(orderId);
            northwindContext.Orders.Remove(orderDelete);
            northwindContext.SaveChanges();
        }
    }
}
