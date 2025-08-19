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

namespace Northwind.RegionForms
{
    public partial class Regions : UserControl
    {
        private readonly RegionModal regionModal;
        private readonly IRegionRepository regionRepository;

        public Regions( RegionModal regionModal,IRegionRepository regionRepository)
        {
            InitializeComponent();
            Load += Regions_Load;
            this.regionModal = regionModal;
            this.regionRepository = regionRepository;
        }

        private void Regions_Load(object? sender, EventArgs e)
        {
            LoadRegion();
        }

        private void LoadRegion()
        {
            dataGridView1.DataSource = regionRepository.GetAllRegions();
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (regionModal.ShowDialog() == DialogResult.OK)
            {
                LoadRegion();
            }
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige una Region!!");
                return;
            }
            else
            {
                var region = (CoreEntidades.Entidades.Region)dataGridView1.SelectedRows[0].DataBoundItem;
                regionModal.init(region);
                if (regionModal.ShowDialog() == DialogResult.OK)
                {
                    LoadRegion();
                }
            }

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)
            {
                MessageBox.Show("Elige una Region!!");
                return;
            }

            if (MessageBox.Show("estas seguro?", "Borrar Region", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                var region = (CoreEntidades.Entidades.Region)dataGridView1.SelectedRows[0].DataBoundItem;
                regionRepository.DeleteRegion(region.RegionId);
                LoadRegion();

            }
        }
    }
}
