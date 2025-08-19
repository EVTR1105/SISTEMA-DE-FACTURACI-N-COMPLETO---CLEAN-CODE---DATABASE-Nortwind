using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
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
    public partial class Products : UserControl
    {
        
        private readonly ProductModal productModal;
        private readonly IProductRepository productRepository;

        public Products( ProductModal productModal, IProductRepository productRepository)
        {
            InitializeComponent();
            Load += Products_Load;
            this.productModal = productModal;
            this.productRepository = productRepository;
        }

        private void Products_Load(object? sender, EventArgs e)
        {
            LoadProduct();
        }

        private void LoadProduct()
        {
            dataGridView1.DataSource = productRepository.GetAllProducts();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (productModal.ShowDialog() == DialogResult.OK)
            {
                LoadProduct();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un Producto!!");
                return;
            }
            else
            {
                var product = (Product)dataGridView1.SelectedRows[0].DataBoundItem;
                productModal.init(product);
                if (productModal.ShowDialog() == DialogResult.OK)
                {
                    LoadProduct();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un producto!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var productos = (Product)dataGridView1.SelectedRows[0].DataBoundItem;
                productRepository.DeleteProduct(productos.ProductId);
                LoadProduct();

            }
        }
    }
}
