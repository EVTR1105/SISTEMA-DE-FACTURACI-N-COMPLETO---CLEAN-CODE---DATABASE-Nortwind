using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateTerritory;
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

namespace Northwind.TerritoryForms
{
    public partial class TerritoryModal : Form
    {
        private readonly ITerritoryRepository territoryRepository;
        private readonly NorthwindContext northwindContext;
        private readonly IRegionRepository regionRepository;
        private readonly ICreateTerritoryServices createTerritoryServices;
        private Territory? editingterritory;
        public TerritoryModal(ITerritoryRepository territoryRepository, NorthwindContext northwindContext , IRegionRepository regionRepository,ICreateTerritoryServices createTerritoryServices)
        {
            InitializeComponent();
            this.territoryRepository = territoryRepository;
            this.northwindContext = northwindContext;
            this.regionRepository = regionRepository;
            this.createTerritoryServices = createTerritoryServices;
            Load += TerritoryModal_Load;
            FormClosing += TerritoryModal_FormClosing;
        }

        private void TerritoryModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            territoryDescriptiotxt.Text = "";
            textBox1.Text = "";
            editingterritory = null;
        }

        private void TerritoryModal_Load(object? sender, EventArgs e)
        {
            region.DataSource = regionRepository.GetAllRegions();
        
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (editingterritory == null)
                {
                    var request = new CreateTerritoryRequest
                    {
                        territoryID = textBox1.Text,
                        TerritoryDescription = territoryDescriptiotxt.Text,
                        RegionId = (int)region.SelectedValue
                    };

                    createTerritoryServices.CreateTerritory(request);
                }
                else
                {
                    var territoryUpdate = northwindContext.Territories.Find(editingterritory.TerritoryId);
                    territoryUpdate.TerritoryDescription = territoryDescriptiotxt.Text;
                    territoryUpdate.RegionId = (int)region.SelectedValue;

                    territoryRepository.EditTerritory(territoryUpdate);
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


        public void init(Territory? territory)
        {
            editingterritory = territory;
            textBox1.Text = territory.TerritoryId;
            territoryDescriptiotxt.Text = territory.TerritoryDescription;
            region.SelectedValue = territory.RegionId;

        }

        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }


}
