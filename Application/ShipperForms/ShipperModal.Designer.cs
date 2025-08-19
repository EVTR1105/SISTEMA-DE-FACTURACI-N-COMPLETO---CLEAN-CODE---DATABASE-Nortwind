namespace Northwind.ShipperForms
{
    partial class ShipperModal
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
            companynametxt = new TextBox();
            label1 = new Label();
            phonetxt = new TextBox();
            label2 = new Label();
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            panel1 = new Panel();
            label7 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // companynametxt
            // 
            companynametxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            companynametxt.Location = new Point(12, 104);
            companynametxt.Name = "companynametxt";
            companynametxt.Size = new Size(262, 27);
            companynametxt.TabIndex = 23;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 81);
            label1.Name = "label1";
            label1.Size = new Size(147, 19);
            label1.TabIndex = 22;
            label1.Text = "Company Name";
            // 
            // phonetxt
            // 
            phonetxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            phonetxt.Location = new Point(12, 171);
            phonetxt.Name = "phonetxt";
            phonetxt.Size = new Size(262, 27);
            phonetxt.TabIndex = 25;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 149);
            label2.Name = "label2";
            label2.Size = new Size(61, 19);
            label2.TabIndex = 24;
            label2.Text = "Phone";
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(211, 281);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(81, 34);
            Cancelbtn.TabIndex = 30;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(124, 281);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 29;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(295, 61);
            panel1.TabIndex = 50;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(3, 8);
            label7.Name = "label7";
            label7.Size = new Size(140, 40);
            label7.TabIndex = 49;
            label7.Text = "Shipper";
            // 
            // ShipperModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(304, 327);
            Controls.Add(panel1);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(phonetxt);
            Controls.Add(label2);
            Controls.Add(companynametxt);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ShipperModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "x";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox companynametxt;
        private Label label1;
        private TextBox phonetxt;
        private Label label2;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private Panel panel1;
        private Label label7;
    }
}