using FluentValidation;
using Northwind.Application;
using Northwind.CategoryForms;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure.Repositories;
using Northwind.OrderDetailsForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind.OrderForms
{
    public partial class NewOrder : UserControl
    {
        private readonly NorthwindContext northwindContext;
        private readonly IOrderRepository orderRepository;
        private readonly IOrderDetailsRepository orderDetailsRepository;
        private readonly OrderdetailModal orderdetailModal;
        private readonly ICreateOrderService createOrderService;
        private Order? existingOrder;

        public NewOrder(NorthwindContext northwindContext,IOrderRepository orderRepository, IOrderDetailsRepository orderDetailsRepository, OrderdetailModal orderdetailModal,ICreateOrderService createOrderService)
        {
            InitializeComponent();
            this.northwindContext = northwindContext;
            this.orderRepository = orderRepository;
            this.orderDetailsRepository = orderDetailsRepository;
            this.orderdetailModal = orderdetailModal;
            this.createOrderService = createOrderService;
            Load += NewOrder_Load;
        }

        private void NewOrder_Load(object? sender, EventArgs e)
        {
            customertxt.DataSource = northwindContext.Customers.ToList();
            employeetxt.DataSource = northwindContext.Employees.ToList();
            Shipviatxt.DataSource = northwindContext.Shippers.ToList();
           
        }

        private void LoadDetails()
        {

            dataGridView1.DataSource = null;

            dataGridView1.DataSource = orderDetailsRepository.GetOrderDetailsList();

            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (existingOrder == null)
                {

                    var request = new CreateOrderRequest
                    {

                        CustomerId = customertxt.SelectedValue?.ToString(),
                        EmployeeId = (int)employeetxt.SelectedValue,
                        OrderDate = dateTimePicker1.Value,
                        RequiredDate = dateTimePicker2.Value,
                        ShippedDate = dateTimePicker3.Value,
                        ShipName = Shipnametxt.Text,
                        ShipAddress = shipaddresstxt.Text,
                        ShipCity = shipcitytxt.Text,
                        ShipRegion = shipregiontxt.Text,
                        ShipPostalCode = shippostalcodetxt.Text,
                        ShipCountry = shipcountrytxt.Text,
                        ShipVia = (int)Shipviatxt.SelectedValue,
                        Freight = decimal.Parse(freight.Text)
                    };


                    var order = createOrderService.CreateOrder(request);
                    var lastOrder = northwindContext.Orders
                                   .OrderByDescending(o => o.OrderId)
                                   .FirstOrDefault();

                    orderDetailsRepository.AddOrdersDetails(lastOrder);
                    MessageBox.Show("Orden creada correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else {
                    existingOrder.CustomerId = customertxt.SelectedValue?.ToString();
                    existingOrder.EmployeeId = (int)employeetxt.SelectedValue;
                    existingOrder.OrderDate = dateTimePicker1.Value;
                    existingOrder.RequiredDate = dateTimePicker2.Value;
                    existingOrder.ShippedDate = dateTimePicker3.Value;
                    existingOrder.ShipName = Shipnametxt.Text;
                    existingOrder.ShipAddress = shipaddresstxt.Text;
                    existingOrder.ShipCity = shipcitytxt.Text;
                    existingOrder.ShipRegion = shipregiontxt.Text;
                    existingOrder.ShipPostalCode = shippostalcodetxt.Text;
                    existingOrder.ShipCountry = shipcountrytxt.Text;
                    existingOrder.ShipVia = (int)Shipviatxt.SelectedValue;
                    existingOrder.Freight = decimal.Parse(freight.Text);


                    orderRepository.EditOrder(existingOrder);
                } 
            }
            
            catch (ValidationException ex)
            {
                var messages = string.Join("\n", ex.Errors.Select(a => a.ErrorMessage));
                MessageBox.Show(messages, "Validation Messages", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (orderdetailModal.ShowDialog() == DialogResult.OK)
            {
                LoadDetails();
                calcularSubtotal();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un detalle!!");
                return;
            }
            else
            {
                var Detail = (OrderDetail)dataGridView1.SelectedRows[0].DataBoundItem;
                orderdetailModal.init(Detail);
                if (orderdetailModal.ShowDialog() == DialogResult.OK)
                {
                    LoadDetails();
                    calcularSubtotal();
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un detalle!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar detalle", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var detail = (OrderDetail)dataGridView1.SelectedRows[0].DataBoundItem;
                orderDetailsRepository.DeleteOrderDetailFromCart(detail);
                LoadDetails();
                calcularSubtotal();

            }
        }

        private void freight_TextChanged(object sender, EventArgs e)
        {
            decimal subtotal = 0;
            decimal.TryParse(Subtotaltxt.Text.Replace("$", ""), out subtotal);

            decimal envio = 0;
            decimal.TryParse(freight.Text, out envio);

            decimal total = subtotal + envio;
            totaltxt.Text = total.ToString("C2") ;
        }

        private void calcularSubtotal()
        {

            decimal subtotal = orderDetailsRepository.CalculateSubtotal(orderDetailsRepository.GetOrderDetailsList().ToList());
            Subtotaltxt.Text = subtotal.ToString("C2");


            Subtotaltxt.Text = subtotal.ToString("C2");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("si borras se perderan todos los detalles , estas seguro?", "Borrar orden", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                this.Parent.Controls.Remove(this);
                this.Dispose();
            }


        }
    }
}
