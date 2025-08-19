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

namespace Northwind.TerritoryForms
{
    public partial class Territories : UserControl
    {
       
        private readonly TerritoryModal territoryModal;
        private readonly ITerritoryRepository territoryRepository;

        public Territories( TerritoryModal territoryModal,ITerritoryRepository territoryRepository)
        {
            InitializeComponent();
            Load += Territories_Load;
            this.territoryModal = territoryModal;
            this.territoryRepository = territoryRepository;
        }

        private void Territories_Load(object? sender, EventArgs e)
        {
            LoadTerritory();
        }

        private void LoadTerritory()
        {
            dataGridView1.DataSource = territoryRepository.GetAllTerritories();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (territoryModal.ShowDialog() == DialogResult.OK)
            {
                LoadTerritory();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un territorio!!");
                return;
            }
            else
            {
                var Territory = (Territory)dataGridView1.SelectedRows[0].DataBoundItem;
                territoryModal.init(Territory);
                if (territoryModal.ShowDialog() == DialogResult.OK)
                {
                    LoadTerritory();
                }
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige un territorio!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar territorio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var territory = (Territory)dataGridView1.SelectedRows[0].DataBoundItem;
                territoryRepository.DeleteTerritory(territory.TerritoryId);
                LoadTerritory();

            }
        }
    }
}
