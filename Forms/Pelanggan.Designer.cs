namespace WorkingSpace.Forms
{
    partial class Pelanggan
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
            txt_role = new Label();
            txt_username = new Label();
            label1 = new Label();
            panel2 = new Panel();
            txt_page = new Label();
            btn_next = new Button();
            btn_back = new Button();
            content = new FlowLayoutPanel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumAquamarine;
            panel1.Controls.Add(button4);
            panel1.Controls.Add(txt_role);
            panel1.Controls.Add(txt_username);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 761);
            panel1.TabIndex = 1;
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
            // txt_role
            // 
            txt_role.AutoSize = true;
            txt_role.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_role.Location = new Point(12, 51);
            txt_role.Name = "txt_role";
            txt_role.Size = new Size(93, 15);
            txt_role.TabIndex = 2;
            txt_role.Text = "Have a nice day!";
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
            // panel2
            // 
            panel2.BackColor = SystemColors.AppWorkspace;
            panel2.Controls.Add(txt_page);
            panel2.Controls.Add(btn_next);
            panel2.Controls.Add(btn_back);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(200, 722);
            panel2.Name = "panel2";
            panel2.Size = new Size(984, 39);
            panel2.TabIndex = 2;
            // 
            // txt_page
            // 
            txt_page.AutoSize = true;
            txt_page.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_page.Location = new Point(454, 4);
            txt_page.Name = "txt_page";
            txt_page.Size = new Size(63, 25);
            txt_page.TabIndex = 5;
            txt_page.Text = "label2";
            // 
            // btn_next
            // 
            btn_next.Location = new Point(878, 3);
            btn_next.Name = "btn_next";
            btn_next.Size = new Size(103, 33);
            btn_next.TabIndex = 4;
            btn_next.Text = "NEXT";
            btn_next.UseVisualStyleBackColor = true;
            // 
            // btn_back
            // 
            btn_back.Location = new Point(6, 3);
            btn_back.Name = "btn_back";
            btn_back.Size = new Size(103, 33);
            btn_back.TabIndex = 3;
            btn_back.Text = "BACK";
            btn_back.UseVisualStyleBackColor = true;
            // 
            // content
            // 
            content.Dock = DockStyle.Fill;
            content.Location = new Point(200, 0);
            content.Name = "content";
            content.Size = new Size(984, 722);
            content.TabIndex = 3;
            content.Paint += content_Paint_1;
            // 
            // Pelanggan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(content);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Pelanggan";
            Size = new Size(1184, 761);
            Load += Pelanggan_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button4;
        private Label txt_username;
        private Label label1;
        private Label txt_role;
        private Panel panel2;
        private Label txt_page;
        private Button btn_next;
        private Button btn_back;
        private FlowLayoutPanel content;
    }
}
