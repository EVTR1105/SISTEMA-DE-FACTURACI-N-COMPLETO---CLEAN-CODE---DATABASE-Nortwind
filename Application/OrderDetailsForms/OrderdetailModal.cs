using FluentValidation;
using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using Northwind.Infrastructure.Repositories;
using Northwind.ProductForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind.OrderDetailsForms
{

    public partial class OrderdetailModal : Form
    {
        private readonly IOrderDetailsRepository orderDetailsRepository;
        private readonly IProductRepository productRepository;
        private readonly ICreateOrderDetailService createOrderDetailService;
        private OrderDetail? editingDetail;
        public  List<CreateOrderDetailRequest> orderDetailsList = new List<CreateOrderDetailRequest>();


        public OrderdetailModal( IOrderDetailsRepository orderDetailsRepository,IProductRepository productRepository, ICreateOrderDetailService createOrderDetailService)
        {
            InitializeComponent();
            this.orderDetailsRepository = orderDetailsRepository;
            this.productRepository = productRepository;
            this.createOrderDetailService = createOrderDetailService;
            FormClosing += OrderdetailModal_FormClosing;
            Load += OrderdetailModal_Load;
        }

        private void OrderdetailModal_Load(object? sender, EventArgs e)
        {
            dataGridView1.DataSource = productRepository.GetAllProducts();
            

        }

        private void OrderdetailModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            UnitPricetxt.Value = 0;
            quantitytxt.Value = 0;
            discounttxt.Value = 0;
            editingDetail = null;

        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (editingDetail == null)
                {
                    var request = new CreateOrderDetailRequest
                    {
                        Productname = dataGridView1.CurrentRow.Cells[1].Value.ToString(),
                        ProductId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value),
                        UnitPrice = Convert.ToDecimal(UnitPricetxt.Value),
                        Quantity = (short)quantitytxt.Value,
                        Discount = float.Parse(discounttxt.Text)
                    };

                    createOrderDetailService.CreateOrderDetail(request);




                }
                else
                {
                    var orderDetailUpdate = orderDetailsRepository
                        .GetOrderDetailsList()
                        .FirstOrDefault(od => od.ProductId == editingDetail.ProductId);

                    if (orderDetailUpdate != null)
                    {
                        orderDetailUpdate.Productname = dataGridView1.CurrentRow.Cells[1].Value.ToString();
                        orderDetailUpdate.ProductId = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                        orderDetailUpdate.UnitPrice = Convert.ToDecimal(UnitPricetxt.Value);
                        orderDetailUpdate.Quantity = (short)quantitytxt.Value;
                        orderDetailUpdate.Discount = float.Parse(discounttxt.Text);

                        orderDetailsRepository.EditOrderDetailInCart(orderDetailUpdate);
                    }
                }

               
            }
            catch (ValidationException ex)
            {
                var messages = string.Join("\n", ex.Errors.Select(a => a.ErrorMessage));
                MessageBox.Show(messages, "Validation Messages", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            

        }   

        public void init(OrderDetail? orderDetail)
        {
            editingDetail = orderDetail;
            
            
                UnitPricetxt.Value = orderDetail.UnitPrice;
                quantitytxt.Value = orderDetail.Quantity;
                discounttxt.Text = orderDetail.Discount.ToString();
            
        }

        private void Cancelbtn_Click_1(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
