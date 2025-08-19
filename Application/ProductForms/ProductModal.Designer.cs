namespace Northwind.ProductForms
{
    partial class ProductModal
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
            quantitytxt = new TextBox();
            unitstocktxt = new NumericUpDown();
            unitpricetxt = new NumericUpDown();
            categorynametxt = new ComboBox();
            categoryBindingSource = new BindingSource(components);
            Suppliernametxt = new ComboBox();
            supplierBindingSource = new BindingSource(components);
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            productnametxt = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)unitstocktxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unitpricetxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)supplierBindingSource).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // quantitytxt
            // 
            quantitytxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            quantitytxt.Location = new Point(169, 228);
            quantitytxt.Name = "quantitytxt";
            quantitytxt.Size = new Size(240, 27);
            quantitytxt.TabIndex = 33;
            // 
            // unitstocktxt
            // 
            unitstocktxt.Location = new Point(168, 324);
            unitstocktxt.Name = "unitstocktxt";
            unitstocktxt.Size = new Size(189, 27);
            unitstocktxt.TabIndex = 32;
            // 
            // unitpricetxt
            // 
            unitpricetxt.Location = new Point(168, 277);
            unitpricetxt.Name = "unitpricetxt";
            unitpricetxt.Size = new Size(189, 27);
            unitpricetxt.TabIndex = 31;
            // 
            // categorynametxt
            // 
            categorynametxt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            categorynametxt.DataSource = categoryBindingSource;
            categorynametxt.DisplayMember = "CategoryName";
            categorynametxt.FormattingEnabled = true;
            categorynametxt.Location = new Point(168, 179);
            categorynametxt.Name = "categorynametxt";
            categorynametxt.Size = new Size(240, 28);
            categorynametxt.TabIndex = 30;
            categorynametxt.ValueMember = "CategoryId";
            // 
            // categoryBindingSource
            // 
            categoryBindingSource.DataSource = typeof(CoreEntidades.Entidades.Category);
            // 
            // Suppliernametxt
            // 
            Suppliernametxt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Suppliernametxt.DataSource = supplierBindingSource;
            Suppliernametxt.DisplayMember = "CompanyName";
            Suppliernametxt.FormattingEnabled = true;
            Suppliernametxt.Location = new Point(168, 130);
            Suppliernametxt.Name = "Suppliernametxt";
            Suppliernametxt.Size = new Size(240, 28);
            Suppliernametxt.TabIndex = 29;
            Suppliernametxt.ValueMember = "SupplierId";
            // 
            // supplierBindingSource
            // 
            supplierBindingSource.DataSource = typeof(CoreEntidades.Entidades.Supplier);
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(325, 380);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(81, 34);
            Cancelbtn.TabIndex = 28;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(238, 380);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 27;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(42, 324);
            label6.Name = "label6";
            label6.Size = new Size(120, 19);
            label6.TabIndex = 26;
            label6.Text = "Units In Stock:";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(74, 277);
            label5.Name = "label5";
            label5.Size = new Size(88, 19);
            label5.TabIndex = 25;
            label5.Text = "Unit Price:";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 231);
            label4.Name = "label4";
            label4.Size = new Size(145, 19);
            label4.TabIndex = 24;
            label4.Text = "Quantity Per Unit:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 179);
            label3.Name = "label3";
            label3.Size = new Size(146, 19);
            label3.TabIndex = 23;
            label3.Text = "Category Name:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 130);
            label2.Name = "label2";
            label2.Size = new Size(135, 19);
            label2.TabIndex = 22;
            label2.Text = "Supplier Name:";
            // 
            // productnametxt
            // 
            productnametxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productnametxt.Location = new Point(168, 79);
            productnametxt.Name = "productnametxt";
            productnametxt.Size = new Size(240, 27);
            productnametxt.TabIndex = 21;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 82);
            label1.Name = "label1";
            label1.Size = new Size(132, 19);
            label1.TabIndex = 20;
            label1.Text = "Product Name:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(421, 61);
            panel1.TabIndex = 49;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(3, 8);
            label7.Name = "label7";
            label7.Size = new Size(158, 40);
            label7.TabIndex = 49;
            label7.Text = "Products";
            // 
            // ProductModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 446);
            Controls.Add(panel1);
            Controls.Add(quantitytxt);
            Controls.Add(unitstocktxt);
            Controls.Add(unitpricetxt);
            Controls.Add(categorynametxt);
            Controls.Add(Suppliernametxt);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(productnametxt);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProductModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProductModal";
            Load += ProductModal_Load;
            ((System.ComponentModel.ISupportInitialize)unitstocktxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)unitpricetxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)categoryBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)supplierBindingSource).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox quantitytxt;
        private NumericUpDown unitstocktxt;
        private NumericUpDown unitpricetxt;
        private ComboBox categorynametxt;
        private ComboBox Suppliernametxt;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox productnametxt;
        private Label label1;
        private BindingSource categoryBindingSource;
        private BindingSource supplierBindingSource;
        private Panel panel1;
        private Label label7;
    }
}