using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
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

namespace Northwind.EmployeeForms
{
    public partial class Employees : UserControl
    {
        private readonly EmployeeModal employeeModal;
        private readonly IEmployeeRepository employeeRepository;

        public Employees( EmployeeModal employeeModal, IEmployeeRepository employeeRepository)
        {
            InitializeComponent();
            Load += Employees_Load;
            this.employeeModal = employeeModal;
            this.employeeRepository = employeeRepository;
        }

        private void Employees_Load(object? sender, EventArgs e)
        {
            loademployees();
        }

        private void loademployees()
        {
            dataGridView1.DataSource = employeeRepository.GetAllEmployees();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (employeeModal.ShowDialog() == DialogResult.OK)
            {
                loademployees();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un empleado!!");
                return;
            }
            else
            {
                var employee = (Employee)dataGridView1.SelectedRows[0].DataBoundItem;
                employeeModal.init(employee);
                if (employeeModal.ShowDialog() == DialogResult.OK)
                {
                    loademployees();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un empleado!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar empleado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var employee = (Employee)dataGridView1.SelectedRows[0].DataBoundItem;
                employeeRepository.DeleteEmployee(employee.EmployeeId);
                loademployees();

            }
        }
    }
}
