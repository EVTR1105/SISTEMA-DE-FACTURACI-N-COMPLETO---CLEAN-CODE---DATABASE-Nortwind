namespace Northwind.CategoryForms
{
    partial class CategoryModal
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
            button1 = new Button();
            textBox2 = new TextBox();
            Description = new TextBox();
            Cancelbtn = new Button();
            Acceptbtn = new Button();
            label3 = new Label();
            label2 = new Label();
            Categorienametxt = new TextBox();
            label1 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.Location = new Point(320, 214);
            button1.Name = "button1";
            button1.Size = new Size(72, 26);
            button1.TabIndex = 47;
            button1.Text = "File";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.Location = new Point(164, 213);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(147, 27);
            textBox2.TabIndex = 46;
            // 
            // Description
            // 
            Description.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Description.Location = new Point(164, 146);
            Description.Multiline = true;
            Description.Name = "Description";
            Description.Size = new Size(228, 54);
            Description.TabIndex = 45;
            // 
            // Cancelbtn
            // 
            Cancelbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Cancelbtn.Location = new Point(317, 281);
            Cancelbtn.Name = "Cancelbtn";
            Cancelbtn.Size = new Size(83, 34);
            Cancelbtn.TabIndex = 44;
            Cancelbtn.Text = "Cancel";
            Cancelbtn.UseVisualStyleBackColor = true;
            Cancelbtn.Click += Cancelbtn_Click;
            // 
            // Acceptbtn
            // 
            Acceptbtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Acceptbtn.Location = new Point(230, 281);
            Acceptbtn.Name = "Acceptbtn";
            Acceptbtn.Size = new Size(81, 34);
            Acceptbtn.TabIndex = 43;
            Acceptbtn.Text = "Accept";
            Acceptbtn.UseVisualStyleBackColor = true;
            Acceptbtn.Click += Acceptbtn_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(90, 216);
            label3.Name = "label3";
            label3.Size = new Size(68, 19);
            label3.TabIndex = 42;
            label3.Text = "Image:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(53, 149);
            label2.Name = "label2";
            label2.Size = new Size(105, 19);
            label2.TabIndex = 41;
            label2.Text = "Description:";
            // 
            // Categorienametxt
            // 
            Categorienametxt.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Categorienametxt.Location = new Point(164, 98);
            Categorienametxt.Name = "Categorienametxt";
            Categorienametxt.Size = new Size(228, 27);
            Categorienametxt.TabIndex = 40;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Century Gothic", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 101);
            label1.Name = "label1";
            label1.Size = new Size(146, 19);
            label1.TabIndex = 39;
            label1.Text = "Category Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Century Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(3, 8);
            label4.Name = "label4";
            label4.Size = new Size(173, 40);
            label4.TabIndex = 49;
            label4.Text = "Category";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(64, 64, 64);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label4);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(413, 61);
            panel1.TabIndex = 48;
            // 
            // CategoryModal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 336);
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(textBox2);
            Controls.Add(Description);
            Controls.Add(Cancelbtn);
            Controls.Add(Acceptbtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(Categorienametxt);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "CategoryModal";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBox2;
        private TextBox Description;
        private Button Cancelbtn;
        private Button Acceptbtn;
        private Label label3;
        private Label label2;
        private TextBox Categorienametxt;
        private Label label1;
        private Label label4;
        private Panel panel1;
    }
}