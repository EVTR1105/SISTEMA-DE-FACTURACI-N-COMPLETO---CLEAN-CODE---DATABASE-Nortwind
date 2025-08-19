namespace Northwind.OrderForms
{
    partial class NewOrder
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            shipcountrytxt = new TextBox();
            shippostalcodetxt = new TextBox();
            shipregiontxt = new TextBox();
            shipcitytxt = new TextBox();
            shipaddresstxt = new TextBox();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            freight = new TextBox();
            totaltxt = new TextBox();
            label10 = new Label();
            Subtotaltxt = new TextBox();
            label8 = new Label();
            label9 = new Label();
            Shipviatxt = new ComboBox();
            shipperBindingSource = new BindingSource(components);
            Shipnametxt = new TextBox();
            label7 = new Label();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            dateTimePicker3 = new DateTimePicker();
            label5 = new Label();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker1 = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            employeetxt = new ComboBox();
            employeeBindingSource = new BindingSource(components);
            customertxt = new ComboBox();
            customerBindingSource = new BindingSource(components);
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)shipperBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).BeginInit();
            SuspendLayout();
            // 
            // button5
            // 
            button5.BackColor = SystemColors.Control;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.Blue;
            button5.Location = new Point(326, 281);
            button5.Name = "button5";
            button5.Size = new Size(93, 29);
            button5.TabIndex = 106;
            button5.Text = "✖️ Delete";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.Control;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.Blue;
            button4.Location = new Point(227, 281);
            button4.Name = "button4";
            button4.Size = new Size(93, 29);
            button4.TabIndex = 105;
            button4.Text = "📝Edit";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.Control;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Blue;
            button3.Location = new Point(43, 281);
            button3.Name = "button3";
            button3.Size = new Size(178, 29);
            button3.TabIndex = 104;
            button3.Text = "☀️ New Order Details";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightGray;
            button2.FlatAppearance.BorderColor = Color.Black;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 224, 224);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 128, 128);
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.ControlText;
            button2.Location = new Point(828, 20);
            button2.Name = "button2";
            button2.Size = new Size(134, 29);
            button2.TabIndex = 103;
            button2.Text = "✖️Delete Order";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGray;
            button1.FlatAppearance.BorderColor = Color.Black;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(224, 224, 224);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(128, 255, 128);
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = SystemColors.ControlText;
            button1.Location = new Point(672, 20);
            button1.Name = "button1";
            button1.Size = new Size(134, 29);
            button1.TabIndex = 102;
            button1.Text = "\U0001f9feCreate Order";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // shipcountrytxt
            // 
            shipcountrytxt.Location = new Point(779, 247);
            shipcountrytxt.Name = "shipcountrytxt";
            shipcountrytxt.Size = new Size(184, 27);
            shipcountrytxt.TabIndex = 101;
            shipcountrytxt.TextAlign = HorizontalAlignment.Right;
            // 
            // shippostalcodetxt
            // 
            shippostalcodetxt.Location = new Point(779, 201);
            shippostalcodetxt.Name = "shippostalcodetxt";
            shippostalcodetxt.Size = new Size(184, 27);
            shippostalcodetxt.TabIndex = 100;
            shippostalcodetxt.TextAlign = HorizontalAlignment.Right;
            // 
            // shipregiontxt
            // 
            shipregiontxt.Location = new Point(779, 157);
            shipregiontxt.Name = "shipregiontxt";
            shipregiontxt.Size = new Size(184, 27);
            shipregiontxt.TabIndex = 99;
            shipregiontxt.TextAlign = HorizontalAlignment.Right;
            // 
            // shipcitytxt
            // 
            shipcitytxt.Location = new Point(779, 114);
            shipcitytxt.Name = "shipcitytxt";
            shipcitytxt.Size = new Size(184, 27);
            shipcitytxt.TabIndex = 98;
            shipcitytxt.TextAlign = HorizontalAlignment.Right;
            // 
            // shipaddresstxt
            // 
            shipaddresstxt.Location = new Point(779, 70);
            shipaddresstxt.Name = "shipaddresstxt";
            shipaddresstxt.Size = new Size(184, 27);
            shipaddresstxt.TabIndex = 97;
            shipaddresstxt.TextAlign = HorizontalAlignment.Right;
            // 
            // label15
            // 
            label15.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label15.AutoSize = true;
            label15.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.Location = new Point(597, 247);
            label15.Name = "label15";
            label15.Size = new Size(139, 23);
            label15.TabIndex = 96;
            label15.Text = "Ship Country:";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label14.AutoSize = true;
            label14.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.Location = new Point(597, 203);
            label14.Name = "label14";
            label14.Size = new Size(179, 23);
            label14.TabIndex = 95;
            label14.Text = "Ship postal code:";
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label13.AutoSize = true;
            label13.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.Location = new Point(597, 159);
            label13.Name = "label13";
            label13.Size = new Size(130, 23);
            label13.TabIndex = 94;
            label13.Text = "Ship Region:";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label12.AutoSize = true;
            label12.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(597, 114);
            label12.Name = "label12";
            label12.Size = new Size(101, 23);
            label12.TabIndex = 93;
            label12.Text = "Ship City:";
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(597, 70);
            label11.Name = "label11";
            label11.Size = new Size(140, 23);
            label11.TabIndex = 92;
            label11.Text = "Ship Address:";
            // 
            // freight
            // 
            freight.Location = new Point(744, 548);
            freight.Name = "freight";
            freight.Size = new Size(222, 27);
            freight.TabIndex = 91;
            freight.Text = "0";
            freight.TextChanged += freight_TextChanged;
            // 
            // totaltxt
            // 
            totaltxt.BackColor = SystemColors.Control;
            totaltxt.BorderStyle = BorderStyle.None;
            totaltxt.Location = new Point(744, 595);
            totaltxt.Name = "totaltxt";
            totaltxt.PlaceholderText = "$0.00";
            totaltxt.Size = new Size(222, 20);
            totaltxt.TabIndex = 90;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(628, 594);
            label10.Name = "label10";
            label10.Size = new Size(61, 23);
            label10.TabIndex = 89;
            label10.Text = "Total:";
            // 
            // Subtotaltxt
            // 
            Subtotaltxt.BackColor = SystemColors.Control;
            Subtotaltxt.BorderStyle = BorderStyle.None;
            Subtotaltxt.Location = new Point(744, 506);
            Subtotaltxt.Name = "Subtotaltxt";
            Subtotaltxt.PlaceholderText = "$0.00";
            Subtotaltxt.Size = new Size(222, 20);
            Subtotaltxt.TabIndex = 88;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(628, 549);
            label8.Name = "label8";
            label8.Size = new Size(81, 23);
            label8.TabIndex = 87;
            label8.Text = "Freight:";
            // 
            // label9
            // 
            label9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label9.AutoSize = true;
            label9.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(628, 505);
            label9.Name = "label9";
            label9.Size = new Size(94, 23);
            label9.TabIndex = 86;
            label9.Text = "Subtotal:";
            // 
            // Shipviatxt
            // 
            Shipviatxt.DataSource = shipperBindingSource;
            Shipviatxt.DisplayMember = "CompanyName";
            Shipviatxt.FormattingEnabled = true;
            Shipviatxt.Location = new Point(209, 569);
            Shipviatxt.Name = "Shipviatxt";
            Shipviatxt.Size = new Size(178, 28);
            Shipviatxt.TabIndex = 85;
            Shipviatxt.ValueMember = "ShipperId";
            // 
            // shipperBindingSource
            // 
            shipperBindingSource.DataSource = typeof(CoreEntidades.Entidades.Shipper);
            // 
            // Shipnametxt
            // 
            Shipnametxt.Location = new Point(209, 519);
            Shipnametxt.Name = "Shipnametxt";
            Shipnametxt.Size = new Size(237, 27);
            Shipnametxt.TabIndex = 84;
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(46, 569);
            label7.Name = "label7";
            label7.Size = new Size(91, 23);
            label7.TabIndex = 83;
            label7.Text = "Ship via:";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(46, 519);
            label6.Name = "label6";
            label6.Size = new Size(122, 23);
            label6.TabIndex = 82;
            label6.Text = "Ship Name:";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(41, 316);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(925, 174);
            dataGridView1.TabIndex = 81;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker3.Format = DateTimePickerFormat.Short;
            dateTimePicker3.Location = new Point(220, 243);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(124, 27);
            dateTimePicker3.TabIndex = 80;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(41, 243);
            label5.Name = "label5";
            label5.Size = new Size(147, 23);
            label5.TabIndex = 79;
            label5.Text = "Shipped Date:";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker2.Format = DateTimePickerFormat.Short;
            dateTimePicker2.Location = new Point(220, 199);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(124, 27);
            dateTimePicker2.TabIndex = 78;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(220, 155);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(124, 27);
            dateTimePicker1.TabIndex = 77;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(41, 198);
            label4.Name = "label4";
            label4.Size = new Size(155, 23);
            label4.TabIndex = 76;
            label4.Text = "Required Date:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(41, 155);
            label3.Name = "label3";
            label3.Size = new Size(123, 23);
            label3.TabIndex = 75;
            label3.Text = "Order Date:";
            // 
            // employeetxt
            // 
            employeetxt.DataSource = employeeBindingSource;
            employeetxt.DisplayMember = "FirstName";
            employeetxt.FormattingEnabled = true;
            employeetxt.Location = new Point(220, 109);
            employeetxt.Name = "employeetxt";
            employeetxt.Size = new Size(151, 28);
            employeetxt.TabIndex = 74;
            employeetxt.ValueMember = "EmployeeId";
            // 
            // employeeBindingSource
            // 
            employeeBindingSource.DataSource = typeof(CoreEntidades.Entidades.Employee);
            // 
            // customertxt
            // 
            customertxt.DataSource = customerBindingSource;
            customertxt.DisplayMember = "CompanyName";
            customertxt.FormattingEnabled = true;
            customertxt.Location = new Point(220, 65);
            customertxt.Name = "customertxt";
            customertxt.Size = new Size(151, 28);
            customertxt.TabIndex = 73;
            customertxt.ValueMember = "CustomerId";
            // 
            // customerBindingSource
            // 
            customerBindingSource.DataSource = typeof(CoreEntidades.Entidades.Customer);
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(41, 109);
            label2.Name = "label2";
            label2.Size = new Size(114, 23);
            label2.TabIndex = 72;
            label2.Text = "Employee:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 65);
            label1.Name = "label1";
            label1.Size = new Size(110, 23);
            label1.TabIndex = 71;
            label1.Text = "Customer:";
            // 
            // NewOrder
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(shipcountrytxt);
            Controls.Add(shippostalcodetxt);
            Controls.Add(shipregiontxt);
            Controls.Add(shipcitytxt);
            Controls.Add(shipaddresstxt);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(freight);
            Controls.Add(totaltxt);
            Controls.Add(label10);
            Controls.Add(Subtotaltxt);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(Shipviatxt);
            Controls.Add(Shipnametxt);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dataGridView1);
            Controls.Add(dateTimePicker3);
            Controls.Add(label5);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(employeetxt);
            Controls.Add(customertxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "NewOrder";
            Size = new Size(1006, 637);
            Load += NewOrder_Load;
            ((System.ComponentModel.ISupportInitialize)shipperBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)employeeBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)customerBindingSource).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox shipcountrytxt;
        private TextBox shippostalcodetxt;
        private TextBox shipregiontxt;
        private TextBox shipcitytxt;
        private TextBox shipaddresstxt;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private TextBox freight;
        private TextBox totaltxt;
        private Label label10;
        private TextBox Subtotaltxt;
        private Label label8;
        private Label label9;
        private ComboBox Shipviatxt;
        private TextBox Shipnametxt;
        private Label label7;
        private Label label6;
        private DataGridView dataGridView1;
        private DateTimePicker dateTimePicker3;
        private Label label5;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker1;
        private Label label4;
        private Label label3;
        private ComboBox employeetxt;
        private ComboBox customertxt;
        private Label label2;
        private Label label1;
        private BindingSource shipperBindingSource;
        private BindingSource employeeBindingSource;
        private BindingSource customerBindingSource;
    }
}
