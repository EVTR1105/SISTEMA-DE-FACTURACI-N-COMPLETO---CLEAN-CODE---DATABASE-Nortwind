namespace Northwind.CustomerDemographicsForms
{
    partial class CustomerDemographicsModal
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
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            DemographicsDescriptiotxt = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            label7 = new Label();
            typeid = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(239, 279);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(81, 34);
            Cancelbtn.TabIndex = 78;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(152, 279);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 77;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // DemographicsDescriptiotxt
            // 
            DemographicsDescriptiotxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DemographicsDescriptiotxt.Location = new Point(12, 178);
            DemographicsDescriptiotxt.Multiline = true;
            DemographicsDescriptiotxt.Name = "DemographicsDescriptiotxt";
            DemographicsDescriptiotxt.Size = new Size(258, 67);
            DemographicsDescriptiotxt.TabIndex = 76;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(5, 156);
            label1.Name = "label1";
            label1.Size = new Size(309, 19);
            label1.TabIndex = 75;
            label1.Text = "Customer Demographics Description";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(2, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(325, 61);
            panel1.TabIndex = 74;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Century Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(3, 14);
            label7.Name = "label7";
            label7.Size = new Size(315, 29);
            label7.TabIndex = 49;
            label7.Text = "Customer Demographics";
            // 
            // typeid
            // 
            typeid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            typeid.Location = new Point(12, 108);
            typeid.Multiline = true;
            typeid.Name = "typeid";
            typeid.Size = new Size(258, 29);
            typeid.TabIndex = 80;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(5, 86);
            label2.Name = "label2";
            label2.Size = new Size(152, 19);
            label2.TabIndex = 79;
            label2.Text = "Customer Type Id";
            // 
            // CustomerDemographicsModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(332, 325);
            Controls.Add(typeid);
            Controls.Add(label2);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(DemographicsDescriptiotxt);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerDemographicsModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "CustomerDemographicsModal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Cancelbtn;
        private Button Acceptbtn;
        private TextBox DemographicsDescriptiotxt;
        private Label label1;
        private Panel panel1;
        private Label label7;
        private TextBox typeid;
        private Label label2;
    }
}