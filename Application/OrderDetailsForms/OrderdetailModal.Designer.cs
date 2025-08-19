namespace Northwind.OrderDetailsForms
{
    partial class OrderdetailModal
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
            discounttxt = new NumericUpDown();
            UnitPricetxt = new NumericUpDown();
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            quantitytxt = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)discounttxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UnitPricetxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quantitytxt).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // discounttxt
            // 
            discounttxt.DecimalPlaces = 2;
            discounttxt.Increment = new decimal(new int[] { 5, 0, 0, 131072 });
            discounttxt.Location = new Point(444, 389);
            discounttxt.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            discounttxt.Name = "discounttxt";
            discounttxt.Size = new Size(108, 27);
            discounttxt.TabIndex = 69;
            // 
            // UnitPricetxt
            // 
            UnitPricetxt.Location = new Point(131, 389);
            UnitPricetxt.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            UnitPricetxt.Name = "UnitPricetxt";
            UnitPricetxt.Size = new Size(108, 27);
            UnitPricetxt.TabIndex = 68;
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(540, 478);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(83, 34);
            Cancelbtn.TabIndex = 67;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click_1;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(453, 478);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 66;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // quantitytxt
            // 
            quantitytxt.Location = new Point(131, 441);
            quantitytxt.Name = "quantitytxt";
            quantitytxt.Size = new Size(108, 27);
            quantitytxt.TabIndex = 65;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(329, 391);
            label4.Name = "label4";
            label4.Size = new Size(109, 19);
            label4.TabIndex = 64;
            label4.Text = "% Discount :";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(17, 443);
            label3.Name = "label3";
            label3.Size = new Size(81, 19);
            label3.TabIndex = 63;
            label3.Text = "Quantity:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(17, 394);
            label2.Name = "label2";
            label2.Size = new Size(88, 19);
            label2.TabIndex = 62;
            label2.Text = "Unit Price:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 11);
            label1.Name = "label1";
            label1.Size = new Size(151, 34);
            label1.TabIndex = 61;
            label1.Text = "Productos";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(17, 48);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(606, 314);
            dataGridView1.TabIndex = 60;
            // 
            // OrderdetailModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(640, 522);
            Controls.Add(discounttxt);
            Controls.Add(UnitPricetxt);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(quantitytxt);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "OrderdetailModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "OrderdetailModal";
            ((System.ComponentModel.ISupportInitialize)discounttxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)UnitPricetxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)quantitytxt).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown discounttxt;
        private NumericUpDown UnitPricetxt;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private NumericUpDown quantitytxt;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dataGridView1;
    }
}