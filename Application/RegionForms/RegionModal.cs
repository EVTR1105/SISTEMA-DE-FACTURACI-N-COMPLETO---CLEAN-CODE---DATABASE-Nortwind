using FluentValidation;
using Northwind.Application;
using Northwind.Application.CreateRegion;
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

namespace Northwind.RegionForms
{
    public partial class RegionModal : Form
    {
        private readonly IRegionRepository regionRepository;
        private readonly NorthwindContext northwindContext;
        private readonly ICreateRegionServices createRegionServices;
        private CoreEntidades.Entidades.Region? editingRegion;

        public RegionModal(IRegionRepository regionRepository, NorthwindContext northwindContext, ICreateRegionServices createRegionServices)
        {
            InitializeComponent();
            this.regionRepository = regionRepository;
            this.northwindContext = northwindContext;
            this.createRegionServices = createRegionServices;
            FormClosing += RegionModal_FormClosing;
        }

        private void RegionModal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            RegionDescriptiotxt.Text = "";
            textBox1.Text = "";
            editingRegion = null;
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (editingRegion == null)
                {
                    var request = new CreateRegionRequest
                    {
                        RegionId = string.IsNullOrWhiteSpace(textBox1.Text)? (int?)null:int.Parse(textBox1.Text.Trim()),
                        RegionDescription = RegionDescriptiotxt.Text
                    };

                    createRegionServices.CreateRegion(request);
                }
                else
                {
                    var regionUpdate = northwindContext.Regions.Find(editingRegion.RegionId);
                    regionUpdate.RegionDescription = RegionDescriptiotxt.Text;

                    regionRepository.EditRegion(regionUpdate);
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

        public void init(CoreEntidades.Entidades.Region? region)
        {
            editingRegion = region;
            textBox1.Text = region.RegionId.ToString();
            RegionDescriptiotxt.Text = region.RegionDescription;

        }

        private void Cancelbtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void RegionModal_Load(object sender, EventArgs e)
        {

        }
    }
}
