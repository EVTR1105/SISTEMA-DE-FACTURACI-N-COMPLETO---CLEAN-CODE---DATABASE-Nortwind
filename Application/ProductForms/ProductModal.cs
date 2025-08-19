using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateProduct;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using Northwind.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Northwind.ProductForms
{
    public partial class ProductModal : Form
    {
        private readonly IProductRepository productRepository;
        private readonly ICategoryRepository categoryRepository;
    
        private readonly NorthwindContext northwindContext;
        private readonly ISupplierRepository supplierRepository;
        private readonly ICreateProductServices createProductServices;
        private Product? editingProduct;

  

        public ProductModal(IProductRepository productRepository , ICategoryRepository categoryRepository, NorthwindContext northwindContext,ISupplierRepository supplierRepository,ICreateProductServices createProductServices)
        {
            InitializeComponent();
            this.productRepository = productRepository;
            this.categoryRepository = categoryRepository;
            this.northwindContext = northwindContext;
            this.supplierRepository = supplierRepository;
            this.createProductServices = createProductServices;
            FormClosing += ProductModal_FormClosing;
        }

        private void ProductModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            productnametxt.Text = "";
            quantitytxt.Text = "";
            unitpricetxt.Value = 0;
            unitstocktxt.Value = 0;
            editingProduct = null;
        }

        private void ProductModal_Load(object sender, EventArgs e)
        {
            Suppliernametxt.DataSource = supplierRepository.GetAllSuppliers();
            categorynametxt.DataSource = categoryRepository.GetAllcategories();
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (editingProduct == null)
                {
                    var request = new CreateProductRequest
                    {
                        ProductName = productnametxt.Text,
                        SupplierId = (int)Suppliernametxt.SelectedValue,
                        CategoryId = (int)categorynametxt.SelectedValue,
                        QuantityPerUnit = quantitytxt.Text,
                        UnitPrice = unitpricetxt.Value,
                        UnitsInStock = (short)unitstocktxt.Value
                    };

                    createProductServices.CreateProduct(request);
                }
                else
                {
                    var productUpdate = northwindContext.Products.Find(editingProduct.ProductId);
                    productUpdate.ProductName = productnametxt.Text;
                    productUpdate.SupplierId = (int)Suppliernametxt.SelectedValue;
                    productUpdate.CategoryId = (int)categorynametxt.SelectedValue;
                    productUpdate.QuantityPerUnit = quantitytxt.Text;
                    productUpdate.UnitPrice = unitpricetxt.Value;
                    productUpdate.UnitsInStock = (short)unitstocktxt.Value;

                    productRepository.EditProduct(productUpdate);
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

        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        public void init(Product? product)
        {
            editingProduct = product;
            productnametxt.Text = product.ProductName;
            Suppliernametxt.SelectedValue = product.SupplierId;
            categorynametxt.SelectedValue = product.CategoryId;
            quantitytxt.Text = product.QuantityPerUnit;
            unitpricetxt.Text = product.UnitPrice.ToString();
            unitstocktxt.Text = product.UnitsInStock.ToString();
        }
    }
}
