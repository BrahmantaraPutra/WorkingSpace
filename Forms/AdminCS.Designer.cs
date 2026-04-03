namespace WorkingSpace.Forms
{
    partial class AdminCS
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
            panel1 = new Panel();
            button4 = new Button();
            btn_report = new Button();
            btn_mana = new Button();
            btn_das = new Button();
            txt_role = new Label();
            txt_username = new Label();
            label1 = new Label();
            content = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumAquamarine;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(btn_report);
            panel1.Controls.Add(btn_mana);
            panel1.Controls.Add(btn_das);
            panel1.Controls.Add(txt_role);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 761);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // button4
            // 
            button4.Location = new Point(12, 635);
            button4.Name = "button4";
            button4.Size = new Size(176, 39);
            button4.TabIndex = 6;
            button4.Text = "Logout";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // btn_report
            // 
            btn_report.Location = new Point(12, 197);
            btn_report.Name = "btn_report";
            btn_report.Size = new Size(176, 39);
            btn_report.TabIndex = 5;
            btn_report.Text = "Report";
            btn_report.UseVisualStyleBackColor = true;
            btn_report.Click += button3_Click;
            // 
            // btn_mana
            // 
            btn_mana.Location = new Point(12, 152);
            btn_mana.Name = "btn_mana";
            btn_mana.Size = new Size(176, 39);
            btn_mana.TabIndex = 4;
            btn_mana.Text = "Management";
            btn_mana.UseVisualStyleBackColor = true;
            btn_mana.Click += button2_Click;
            // 
            // btn_das
            // 
            btn_das.Location = new Point(12, 107);
            btn_das.Name = "btn_das";
            btn_das.Size = new Size(176, 39);
            btn_das.TabIndex = 3;
            btn_das.Text = "Dashboard";
            btn_das.UseVisualStyleBackColor = true;
            btn_das.Click += button1_Click;
            // 
            // txt_role
            // 
            txt_role.AutoSize = true;
            txt_role.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_role.Location = new Point(12, 51);
            txt_role.Name = "txt_role";
            txt_role.Size = new Size(27, 15);
            txt_role.TabIndex = 2;
            txt_role.Text = "role";
            // 
            // txt_username
            // 
            txt_username.AutoSize = true;
            txt_username.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_username.Location = new Point(12, 26);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(99, 25);
            txt_username.TabIndex = 1;
            txt_username.Text = "username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 11);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 0;
            label1.Text = "Welcome";
            // 
            // content
            // 
            content.Dock = DockStyle.Fill;
            content.Location = new Point(200, 0);
            content.Name = "content";
            content.Size = new Size(984, 761);
            content.TabIndex = 1;
            content.Paint += content_Paint;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(panel1);
            Name = "Admin";
            Size = new Size(1184, 761);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label txt_username;
        private Label label1;
        private Label txt_role;
        private Button button4;
        private Button btn_report;
        private Button btn_mana;
        private Button btn_das;
        private Panel content;
    }
}
