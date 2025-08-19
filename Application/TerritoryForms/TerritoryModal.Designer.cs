namespace Northwind.TerritoryForms
{
    partial class TerritoryModal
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            label7 = new Label();
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            label2 = new Label();
            territoryDescriptiotxt = new TextBox();
            label1 = new Label();
            region = new ComboBox();
            regionBindingSource = new BindingSource(components);
            categoryBindingSource = new BindingSource(components);
            textBox1 = new TextBox();
            label3 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)regionBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(284, 61);
            panel1.TabIndex = 64;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(3, 8);
            label7.Name = "label7";
            label7.Size = new Size(146, 40);
            label7.TabIndex = 49;
            label7.Text = "Territory";
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(197, 371);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(81, 34);
            Cancelbtn.TabIndex = 66;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(110, 371);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 65;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 265);
            label2.Name = "label2";
            label2.Size = new Size(66, 19);
            label2.TabIndex = 69;
            label2.Text = "Region";
            // 
            // territoryDescriptiotxt
            // 
            territoryDescriptiotxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            territoryDescriptiotxt.Location = new Point(21, 187);
            territoryDescriptiotxt.Multiline = true;
            territoryDescriptiotxt.Name = "territoryDescriptiotxt";
            territoryDescriptiotxt.Size = new Size(233, 67);
            territoryDescriptiotxt.TabIndex = 68;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(21, 165);
            label1.Name = "label1";
            label1.Size = new Size(167, 19);
            label1.TabIndex = 67;
            label1.Text = "Territory Description";
            // 
            // region
            // 
            region.DataSource = regionBindingSource;
            region.DisplayMember = "RegionDescription";
            region.FormattingEnabled = true;
            region.Location = new Point(21, 297);
            region.Name = "region";
            region.Size = new Size(233, 28);
            region.TabIndex = 70;
            region.ValueMember = "RegionId";
            // 
            // regionBindingSource
            // 
            regionBindingSource.DataSource = typeof(CoreEntidades.Entidades.Region);
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(CoreEntidades.Entidades.Category);
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(21, 106);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(233, 34);
            textBox1.TabIndex = 72;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(21, 84);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 71;
            label3.Text = "Territory Id";
            // 
            // TerritoryModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(290, 417);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(region);
            Controls.Add(label2);
            Controls.Add(territoryDescriptiotxt);
            Controls.Add(label1);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TerritoryModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "TerritoryModal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)regionBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label7;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private Label label2;
        private TextBox territoryDescriptiotxt;
        private Label label1;
        private ComboBox region;
        private BindingSource regionBindingSource;
        private BindingSource categoryBindingSource;
        private TextBox textBox1;
        private Label label3;
    }
}