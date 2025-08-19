using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using Northwind.Infrastructure;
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

namespace Northwind.CategoryForms
{
    public partial class Categories : UserControl
    {
        
        private readonly CategoryModal categoryModal;
        private readonly ICategoryRepository categoryRepository;

        public Categories( CategoryModal categoryModal, ICategoryRepository categoryRepository)
        {
            InitializeComponent();
            Load += Categories_Load;
            
            this.categoryModal = categoryModal;
            this.categoryRepository = categoryRepository;
        }

        private void Categories_Load(object? sender, EventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            dataGridView1.DataSource = categoryRepository.GetAllcategories();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (categoryModal.ShowDialog() == DialogResult.OK)
            {
                LoadCategories();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un Categoria!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar Categoria", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var Categoria = (Category)dataGridView1.SelectedRows[0].DataBoundItem;
                categoryRepository.DeleteCategory(Categoria.CategoryId);
                LoadCategories();

            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige una Categoria!!");
                return;
            }
            else
            {
                var category = (Category)dataGridView1.SelectedRows[0].DataBoundItem;
                categoryModal.init(category);
                if (categoryModal.ShowDialog() == DialogResult.OK)
                {
                    LoadCategories();
                }
            }
        }
    }
}
