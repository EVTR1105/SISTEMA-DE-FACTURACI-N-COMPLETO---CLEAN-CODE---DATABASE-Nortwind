using Northwind.Application;
using Northwind.CategoryForms;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.CustomerDemographicsForms;
using Northwind.CustomerForms;
using Northwind.EmployeeForms;
using Northwind.Infrastructure;
using Northwind.Infrastructure.Repositories;
using Northwind.OrderDetailsForms;
using Northwind.OrderForms;
using Northwind.ProductForms;
using Northwind.RegionForms;
using Northwind.ShipperForms;
using Northwind.SupplierForms;
using Northwind.TerritoryForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind
{
    public partial class Menu : Form
    {
        private readonly NorthwindContext northwindContext;
        private readonly ProductModal productModal;
        private readonly CategoryModal categoryModal;
        private readonly ICategoryRepository categoryRepository;
        private readonly SupplierModal supplierModal;
        private readonly ISupplierRepository supplierRepository;
        private readonly IShipperRepository shipperRepository;
        private readonly ShipperModal shipperModal;
        private readonly ITerritoryRepository territoryRepository;
        private readonly TerritoryModal territoryModal;
        private readonly RegionModal regionModal;
        private readonly IRegionRepository regionRepository;
        private readonly ICustomerDemographicsRepository customerDemographicRepository;
        private readonly CustomerDemographicsModal customerDemographicsModal;
        private readonly CustomerModal customerModal;
        private readonly ICustomerRepository customerRepository;
        private readonly EmployeeModal employeeModal;
        private readonly IEmployeeRepository employeeRepository;
        private readonly OrderdetailModal orderdetailModal;
        private readonly IProductRepository productRepository;
        private readonly IOrderRepository orderRepository;
        private readonly IOrderDetailsRepository orderDetailsRepository1;
        private readonly ICreateOrderService createOrderService;

        public Menu(NorthwindContext northwindContext, ProductModal productModal, CategoryModal categoryModal, ICategoryRepository categoryRepository,
            SupplierModal supplierModal, ISupplierRepository supplierRepository, IShipperRepository shipperRepository, ShipperModal shipperModal,
            ITerritoryRepository territoryRepository, TerritoryModal territoryModal, RegionModal regionModal, IRegionRepository regionRepository,
            ICustomerDemographicsRepository customerDemographicRepository, CustomerDemographicsModal customerDemographicsModal, CustomerModal customerModal,
            ICustomerRepository customerRepository, EmployeeModal employeeModal, IEmployeeRepository employeeRepository,
             OrderdetailModal orderdetailModal,IProductRepository productRepository,IOrderRepository orderRepository,IOrderDetailsRepository orderDetailsRepository1,
             ICreateOrderService createOrderService)
        {
            InitializeComponent();
            this.northwindContext = northwindContext;
            this.productModal = productModal;
            this.categoryModal = categoryModal;
            this.categoryRepository = categoryRepository;
            this.supplierModal = supplierModal;
            this.supplierRepository = supplierRepository;
            this.shipperRepository = shipperRepository;
            this.shipperModal = shipperModal;
            this.territoryRepository = territoryRepository;
            this.territoryModal = territoryModal;
            this.regionModal = regionModal;
            this.regionRepository = regionRepository;
            this.customerDemographicRepository = customerDemographicRepository;
            this.customerDemographicsModal = customerDemographicsModal;
            this.customerModal = customerModal;
            this.customerRepository = customerRepository;
            this.employeeModal = employeeModal;
            this.employeeRepository = employeeRepository;
            this.orderdetailModal = orderdetailModal;
            this.productRepository = productRepository;
            this.orderRepository = orderRepository;
            this.orderDetailsRepository1 = orderDetailsRepository1;
            this.createOrderService = createOrderService;
        }

        private void productosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Products( productModal, productRepository) { Dock = DockStyle.Fill });
        }
        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Categories( categoryModal, categoryRepository) { Dock = DockStyle.Fill });
        }

        private void suplidoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Suppliers( supplierModal, supplierRepository) { Dock = DockStyle.Fill });
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ordenesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Employees( employeeModal, employeeRepository) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Customers( customerModal, customerRepository) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new CustomerDemographiscs( customerDemographicsModal, customerDemographicRepository) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Regions( regionModal, regionRepository) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Shippers( shipperRepository, shipperModal) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem9_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new Territories( territoryModal, territoryRepository) { Dock = DockStyle.Fill });
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(new NewOrder(northwindContext,orderRepository, orderDetailsRepository1, orderdetailModal,createOrderService) { Dock = DockStyle.Fill });
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }
    }
}