using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateEmployee;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Northwind.EmployeeForms
{
    public partial class EmployeeModal : Form
    {
        private Employee? employeExisting;
        private readonly IEmployeeRepository employeeRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateEmployeeServices createEmployeeServices;
        byte[] imagenBytes;

        public EmployeeModal(IEmployeeRepository employeeRepository, NorthwindContext northwindContext,ICreateEmployeeServices createEmployeeServices)
        {
            InitializeComponent();
            this.employeeRepository = employeeRepository;
            this.northwindContext = northwindContext;
            this.createEmployeeServices = createEmployeeServices;
            FormClosing += EmployeeModal_FormClosing;
        }

        private void EmployeeModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            Firstnametxt.Text = "";
            LastNametxt.Text = "";
            Titletxt.Text = "";
            TitleOfCourtesytxt.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            Addresstxt.Text = "";
            Citytxt.Text = "";
            regiontxt.Text = "";
            postalcodetxt.Text = "";
            countrytxt.Text = "";
            HomePhone.Text = "";
            extensiontxt.Text = "";
            notetxt.Text = "";
            numericUpDown1.Text = "";
            imagepathtxt.Text = "";
            employeExisting = null;
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (employeExisting == null)
                {
                    var request = new CreateEmployeeRequest
                    {
                        FirstName = Firstnametxt.Text,
                        LastName = LastNametxt.Text,
                        Title = Titletxt.Text,
                        TitleOfCourtesy = TitleOfCourtesytxt.Text,
                        BirthDate = dateTimePicker1.Value,
                        HireDate = dateTimePicker2.Value,
                        Address = Addresstxt.Text,
                        City = Citytxt.Text,
                        Region = regiontxt.Text,
                        PostalCode = postalcodetxt.Text,
                        Country = countrytxt.Text,
                        HomePhone = HomePhone.Text,
                        Extension = extensiontxt.Text,
                        Photo = imagenBytes,
                        Notes = notetxt.Text,
                        ReportsTo = (int)numericUpDown1.Value,
                        PhotoPath = imagepathtxt.Text
                    };

                    createEmployeeServices.CreateEmployee(request);
                }
                else
                {
                    var employeeUpdate = northwindContext.Employees.Find(employeExisting.EmployeeId);
                    employeeUpdate.FirstName = Firstnametxt.Text;
                    employeeUpdate.LastName = LastNametxt.Text;
                    employeeUpdate.Title = Titletxt.Text;
                    employeeUpdate.TitleOfCourtesy = TitleOfCourtesytxt.Text;
                    employeeUpdate.BirthDate = dateTimePicker1.Value;
                    employeeUpdate.HireDate = dateTimePicker2.Value;
                    employeeUpdate.Address = Addresstxt.Text;
                    employeeUpdate.City = Citytxt.Text;
                    employeeUpdate.Region = regiontxt.Text;
                    employeeUpdate.PostalCode = postalcodetxt.Text;
                    employeeUpdate.Country = countrytxt.Text;
                    employeeUpdate.HomePhone = HomePhone.Text;
                    employeeUpdate.Extension = extensiontxt.Text;
                    employeeUpdate.Photo = imagenBytes;
                    employeeUpdate.Notes = notetxt.Text;
                    employeeUpdate.ReportsTo = (int)numericUpDown1.Value;
                    employeeUpdate.PhotoPath = imagepathtxt.Text;

                    employeeRepository.EditEmployee(employeeUpdate);
                }

                DialogResult = DialogResult.OK;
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

        public void init(Employee? employee)
        {
            employeExisting = employee;
            
                Firstnametxt.Text = employee.FirstName;
                LastNametxt.Text = employee.LastName;
                Titletxt.Text = employee.Title;
                TitleOfCourtesytxt.Text = employee.TitleOfCourtesy;
                dateTimePicker1.Value = employee.BirthDate ?? DateTime.Now;
                dateTimePicker2.Value = employee.HireDate ?? DateTime.Now;
                Addresstxt.Text = employee.Address;
                Citytxt.Text = employee.City;
                regiontxt.Text = employee.Region;
                postalcodetxt.Text = employee.PostalCode;
                countrytxt.Text = employee.Country;
                HomePhone.Text = employee.HomePhone;
                extensiontxt.Text = employee.Extension;
                notetxt.Text = employee.Notes;
                numericUpDown1.Value = (decimal)employee.ReportsTo;
                imagepathtxt.Text = employee.PhotoPath;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imágenes JPG y PNG (*.jpg; *.jpeg; *.png)|*.jpg;*.jpeg;*.png";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                imagepathtxt.Text = openFileDialog.FileName;
                imagenBytes = File.ReadAllBytes(openFileDialog.FileName);
            }
        }

        private void imagepathtxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void EmployeeModal_Load(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }
    }
}

