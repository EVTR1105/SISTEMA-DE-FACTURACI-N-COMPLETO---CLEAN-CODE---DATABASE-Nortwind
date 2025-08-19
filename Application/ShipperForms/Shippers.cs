using Northwind.Application;
using Northwind.Core.IRepositories;
using Northwind.CoreEntidades.Entidades;
using Northwind.Infrastructure;
using System;
using System.Windows.Forms;

namespace Northwind.ShipperForms
{
    public partial class Shippers : UserControl
    {

        private readonly IShipperRepository shipperRepository;
        private readonly ShipperModal shipperModal;

        public Shippers( IShipperRepository shipperRepository, ShipperModal shipperModal)
        {
            InitializeComponent();
            Load += Shippers_Load;
            this.shipperRepository = shipperRepository;
            this.shipperModal = shipperModal;
        }

        private void Shippers_Load(object sender, EventArgs e)
        {
            LoadShippers();
        }

        private void LoadShippers()
        {
            dataGridView1.DataSource = shipperRepository.GetAllShippers();
        }


        private void addToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (shipperModal.ShowDialog() == DialogResult.OK)
            {
                LoadShippers();
            }
        }

        private void deleteToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Seleccione un Shipper");
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar?", "Borrar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var shipper = (Shipper)dataGridView1.SelectedRows[0].DataBoundItem;
                shipperRepository.DeleteShipper(shipper.ShipperId);
                LoadShippers();
            }
        }

        private void updateToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Seleccione un Shipper");
                return;
            }

            var shipper = (Shipper)dataGridView1.SelectedRows[0].DataBoundItem;
            shipperModal.Init(shipper);
            if (shipperModal.ShowDialog() == DialogResult.OK)
            {
                LoadShippers();
            }
        }
    }
}
