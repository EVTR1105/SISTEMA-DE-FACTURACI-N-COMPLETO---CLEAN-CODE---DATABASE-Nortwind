using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateCategory;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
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
    public partial class CategoryModal : Form
    {
        private Category? editingCategory;
        private readonly ICategoryRepository categoryRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateCategoryServices createCategoryServices;
        byte[] imagenBytes;

        public CategoryModal(ICategoryRepository categoryRepository, NorthwindContext northwindContext, ICreateCategoryServices createCategoryServices  )
        {
            InitializeComponent();
            this.categoryRepository = categoryRepository;
            this.northwindContext = northwindContext;
            this.createCategoryServices = createCategoryServices;
            FormClosing += CategoryModal_FormClosing;
        }

        private void CategoryModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Description.Text = "";
            Categorienametxt.Text = "";
            editingCategory = null;
        }


        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }


        private void Acceptbtn_Click(object sender, EventArgs e)
        {

            try
            {
                if (editingCategory == null)
                {

                    var request = new CreateCategoryRequest
                    {
                        CategoryName = Categorienametxt.Text,
                        Description = Description.Text,
                        Picture = imagenBytes
                    };

                    createCategoryServices.CreateCategory(request);
                }
                else
                {

                    var categoryUpdate = northwindContext.Categories.Find(editingCategory.CategoryId);
                    categoryUpdate.CategoryName = Categorienametxt.Text;
                    categoryUpdate.Description = Description.Text;
                    categoryUpdate.Picture = imagenBytes;

                    categoryRepository.EditCategory(categoryUpdate);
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
        public void init(Category? category)
        {
            editingCategory = category;
            Categorienametxt.Text = category.CategoryName;
            Description.Text = category.Description;
            imagenBytes = category.Picture;
            textBox2.Text = Convert.ToBase64String(imagenBytes);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imágenes JPG y PNG (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                textBox2.Text = openFileDialog.FileName;
                imagenBytes = File.ReadAllBytes(openFileDialog.FileName);
            }
        }
    }

}
