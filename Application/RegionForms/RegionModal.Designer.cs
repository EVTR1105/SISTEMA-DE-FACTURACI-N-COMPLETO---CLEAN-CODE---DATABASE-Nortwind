namespace Northwind.RegionForms
{
    partial class RegionModal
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
            RegionDescriptiotxt = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            label7 = new Label();
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // RegionDescriptiotxt
            // 
            RegionDescriptiotxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            RegionDescriptiotxt.Location = new Point(12, 184);
            RegionDescriptiotxt.Multiline = true;
            RegionDescriptiotxt.Name = "RegionDescriptiotxt";
            RegionDescriptiotxt.Size = new Size(265, 67);
            RegionDescriptiotxt.TabIndex = 2;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 162);
            label1.Name = "label1";
            label1.Size = new Size(162, 19);
            label1.TabIndex = 6;
            label1.Text = "Region Description";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(311, 61);
            panel1.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(3, 8);
            label7.Name = "label7";
            label7.Size = new Size(131, 40);
            label7.TabIndex = 0;
            label7.Text = "Region";
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(225, 298);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(81, 34);
            Cancelbtn.TabIndex = 4;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(138, 298);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 3;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(13, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(161, 27);
            textBox1.TabIndex = 1;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 94);
            label2.Name = "label2";
            label2.Size = new Size(82, 19);
            label2.TabIndex = 0;
            label2.Text = "RegionId";
            // 
            // RegionModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(318, 344);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(RegionDescriptiotxt);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegionModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            Text = "RegionModal";
            Load += RegionModal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox RegionDescriptiotxt;
        private Label label1;
        private Panel panel1;
        private Label label7;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private TextBox textBox1;
        private Label label2;
    }
}