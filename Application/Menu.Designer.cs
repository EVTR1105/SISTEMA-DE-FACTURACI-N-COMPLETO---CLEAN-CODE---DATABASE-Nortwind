namespace Northwind
{
    partial class Menu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            panel1 = new Panel();
            menuStrip2 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            productosToolStripMenuItem = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            suplidoresToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            EmployeesToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem5 = new ToolStripMenuItem();
            toolStripMenuItem7 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            toolStripMenuItem9 = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            menuStrip2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(252, 0);
            panel1.Margin = new Padding(0, 20, 0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1006, 718);
            panel1.TabIndex = 4;
            // 
            // menuStrip2
            // 
            menuStrip2.BackColor = SystemColors.ActiveCaption;
            menuStrip2.Dock = DockStyle.Left;
            menuStrip2.Font = new Font("Agency FB", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            menuStrip2.ImageScalingSize = new Size(20, 20);
            menuStrip2.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, productosToolStripMenuItem, categoriasToolStripMenuItem, suplidoresToolStripMenuItem, toolStripMenuItem2, EmployeesToolStripMenuItem, toolStripMenuItem5, toolStripMenuItem7, toolStripMenuItem6, toolStripMenuItem8, toolStripMenuItem9, exitToolStripMenuItem });
            menuStrip2.Location = new Point(0, 0);
            menuStrip2.Name = "menuStrip2";
            menuStrip2.Size = new Size(252, 718);
            menuStrip2.TabIndex = 3;
            menuStrip2.Text = "menuStrip2";
            menuStrip2.ItemClicked += menuStrip2_ItemClicked;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Enabled = false;
            toolStripMenuItem1.Margin = new Padding(0, 15, 100, 0);
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(139, 37);
            toolStripMenuItem1.Text = " ☰  MENU  ";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // productosToolStripMenuItem
            // 
            productosToolStripMenuItem.Margin = new Padding(0, 15, 80, 0);
            productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            productosToolStripMenuItem.Size = new Size(159, 37);
            productosToolStripMenuItem.Text = "\U0001f6d2   Productos";
            productosToolStripMenuItem.Click += productosToolStripMenuItem_Click;
            // 
            // categoriasToolStripMenuItem
            // 
            categoriasToolStripMenuItem.Margin = new Padding(0, 15, 80, 0);
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(159, 37);
            categoriasToolStripMenuItem.Text = "🗃️   Categorias";
            categoriasToolStripMenuItem.Click += categoriasToolStripMenuItem_Click;
            // 
            // suplidoresToolStripMenuItem
            // 
            suplidoresToolStripMenuItem.Margin = new Padding(0, 15, 80, 0);
            suplidoresToolStripMenuItem.Name = "suplidoresToolStripMenuItem";
            suplidoresToolStripMenuItem.Size = new Size(159, 37);
            suplidoresToolStripMenuItem.Text = "🚚   Suplidores";
            suplidoresToolStripMenuItem.Click += suplidoresToolStripMenuItem_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem3, toolStripMenuItem4 });
            toolStripMenuItem2.Margin = new Padding(0, 15, 100, 0);
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(139, 37);
            toolStripMenuItem2.Text = "\U0001f9fe   Ordenes";
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(204, 38);
            toolStripMenuItem3.Text = "New Order";
            toolStripMenuItem3.Click += toolStripMenuItem3_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(204, 38);
            toolStripMenuItem4.Text = "view Orders";
            // 
            // EmployeesToolStripMenuItem
            // 
            EmployeesToolStripMenuItem.Margin = new Padding(0, 15, 80, 0);
            EmployeesToolStripMenuItem.Name = "EmployeesToolStripMenuItem";
            EmployeesToolStripMenuItem.Size = new Size(159, 37);
            EmployeesToolStripMenuItem.Text = "👷🏾   Empleados";
            EmployeesToolStripMenuItem.Click += ordenesToolStripMenuItem_Click;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Margin = new Padding(0, 15, 110, 0);
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(129, 37);
            toolStripMenuItem5.Text = "💁‍♂️  Clientes";
            toolStripMenuItem5.Click += toolStripMenuItem5_Click;
            // 
            // toolStripMenuItem7
            // 
            toolStripMenuItem7.Margin = new Padding(0, 15, -10, 0);
            toolStripMenuItem7.Name = "toolStripMenuItem7";
            toolStripMenuItem7.Size = new Size(249, 37);
            toolStripMenuItem7.Text = "🌏  Demografia del Cliente";
            toolStripMenuItem7.Click += toolStripMenuItem7_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Margin = new Padding(0, 15, 100, 0);
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(139, 37);
            toolStripMenuItem6.Text = "🛣️ Regiones";
            toolStripMenuItem6.Click += toolStripMenuItem6_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Margin = new Padding(0, 15, 50, 0);
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(189, 37);
            toolStripMenuItem8.Text = "🚌  Transportistas";
            toolStripMenuItem8.Click += toolStripMenuItem8_Click;
            // 
            // toolStripMenuItem9
            // 
            toolStripMenuItem9.Margin = new Padding(0, 15, 85, 0);
            toolStripMenuItem9.Name = "toolStripMenuItem9";
            toolStripMenuItem9.Size = new Size(154, 37);
            toolStripMenuItem9.Text = "⛳  Territorios";
            toolStripMenuItem9.Click += toolStripMenuItem9_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Margin = new Padding(0, 15, 140, 0);
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(99, 37);
            exitToolStripMenuItem.Text = "❌   Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // Menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1258, 718);
            Controls.Add(panel1);
            Controls.Add(menuStrip2);
            Name = "Menu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menu";
            Load += Menu_Load;
            menuStrip2.ResumeLayout(false);
            menuStrip2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private MenuStrip menuStrip2;
        private ToolStripMenuItem productosToolStripMenuItem;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem suplidoresToolStripMenuItem;
        private ToolStripMenuItem EmployeesToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem toolStripMenuItem8;
        private ToolStripMenuItem toolStripMenuItem9;
    }
}