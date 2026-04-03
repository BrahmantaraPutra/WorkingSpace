namespace WorkingSpace.Forms
{
    partial class Kasir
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
            panel_content = new Panel();
            groupBox3 = new GroupBox();
            btn_qr = new Button();
            btn_confirm = new Button();
            txt_method = new ComboBox();
            label8 = new Label();
            txt_total = new TextBox();
            label7 = new Label();
            groupBox2 = new GroupBox();
            txt_end = new TextBox();
            label6 = new Label();
            txt_start = new TextBox();
            label5 = new Label();
            txt_space = new TextBox();
            label4 = new Label();
            txt_pelanggan = new TextBox();
            label3 = new Label();
            confirm_kode = new Button();
            groupBox1 = new GroupBox();
            txt_kode = new TextBox();
            label2 = new Label();
            panel1.SuspendLayout();
            panel_content.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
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
            panel1.TabIndex = 2;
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
            // txt_role
            // 
            txt_role.AutoSize = true;
            txt_role.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_role.Location = new Point(12, 51);
            txt_role.Name = "txt_role";
            txt_role.Size = new Size(93, 15);
            txt_role.TabIndex = 2;
            txt_role.Text = "Have a nice day!";
            txt_role.Click += txt_role_Click;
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
            // panel_content
            // 
            panel_content.Controls.Add(groupBox3);
            panel_content.Controls.Add(groupBox2);
            panel_content.Controls.Add(confirm_kode);
            panel_content.Controls.Add(groupBox1);
            panel_content.Controls.Add(label2);
            panel_content.Dock = DockStyle.Fill;
            panel_content.Location = new Point(200, 0);
            panel_content.Name = "panel_content";
            panel_content.Size = new Size(984, 761);
            panel_content.TabIndex = 3;
            panel_content.Paint += panel_content_Paint;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btn_qr);
            groupBox3.Controls.Add(btn_confirm);
            groupBox3.Controls.Add(txt_method);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(txt_total);
            groupBox3.Controls.Add(label7);
            groupBox3.Location = new Point(18, 329);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(375, 137);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            groupBox3.Text = "Payments";
            // 
            // btn_qr
            // 
            btn_qr.BackColor = Color.MediumAquamarine;
            btn_qr.Location = new Point(159, 86);
            btn_qr.Name = "btn_qr";
            btn_qr.Size = new Size(102, 38);
            btn_qr.TabIndex = 9;
            btn_qr.Text = "Qris";
            btn_qr.UseVisualStyleBackColor = false;
            btn_qr.Click += button3_Click;
            // 
            // btn_confirm
            // 
            btn_confirm.BackColor = Color.MediumAquamarine;
            btn_confirm.Location = new Point(267, 86);
            btn_confirm.Name = "btn_confirm";
            btn_confirm.Size = new Size(102, 38);
            btn_confirm.TabIndex = 8;
            btn_confirm.Text = "Confirm";
            btn_confirm.UseVisualStyleBackColor = false;
            btn_confirm.Click += btn_confirm_Click;
            // 
            // txt_method
            // 
            txt_method.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_method.FormattingEnabled = true;
            txt_method.Items.AddRange(new object[] { "Qris", "Cash", "Transfer Bank" });
            txt_method.Location = new Point(121, 57);
            txt_method.Name = "txt_method";
            txt_method.Size = new Size(246, 23);
            txt_method.TabIndex = 7;
            txt_method.SelectedIndexChanged += txt_method_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 65);
            label8.Name = "label8";
            label8.Size = new Size(104, 15);
            label8.TabIndex = 6;
            label8.Text = "Payments Method";
            // 
            // txt_total
            // 
            txt_total.Location = new Point(121, 30);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(246, 23);
            txt_total.TabIndex = 5;
            txt_total.TextChanged += txt_total_TextChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 33);
            label7.Name = "label7";
            label7.Size = new Size(51, 15);
            label7.TabIndex = 4;
            label7.Text = "Amount";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_end);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txt_start);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(txt_space);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txt_pelanggan);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(18, 158);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(375, 146);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Detail Booking";
            // 
            // txt_end
            // 
            txt_end.Location = new Point(75, 111);
            txt_end.Name = "txt_end";
            txt_end.ReadOnly = true;
            txt_end.Size = new Size(294, 23);
            txt_end.TabIndex = 7;
            txt_end.TextChanged += txt_end_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 114);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 6;
            label6.Text = "End Time";
            // 
            // txt_start
            // 
            txt_start.Location = new Point(75, 83);
            txt_start.Name = "txt_start";
            txt_start.ReadOnly = true;
            txt_start.Size = new Size(294, 23);
            txt_start.TabIndex = 5;
            txt_start.TextChanged += txt_start_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 86);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 4;
            label5.Text = "Start Time";
            // 
            // txt_space
            // 
            txt_space.Location = new Point(75, 55);
            txt_space.Name = "txt_space";
            txt_space.ReadOnly = true;
            txt_space.Size = new Size(294, 23);
            txt_space.TabIndex = 3;
            txt_space.TextChanged += txt_space_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 58);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 2;
            label4.Text = "Space";
            // 
            // txt_pelanggan
            // 
            txt_pelanggan.Location = new Point(75, 27);
            txt_pelanggan.Name = "txt_pelanggan";
            txt_pelanggan.ReadOnly = true;
            txt_pelanggan.Size = new Size(294, 23);
            txt_pelanggan.TabIndex = 1;
            txt_pelanggan.TextChanged += txt_pelanggan_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 30);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 0;
            label3.Text = "Pelanggan";
            // 
            // confirm_kode
            // 
            confirm_kode.BackColor = Color.MediumAquamarine;
            confirm_kode.Location = new Point(291, 101);
            confirm_kode.Name = "confirm_kode";
            confirm_kode.Size = new Size(102, 38);
            confirm_kode.TabIndex = 4;
            confirm_kode.Text = "Confirm";
            confirm_kode.UseVisualStyleBackColor = false;
            confirm_kode.Click += confirm_kode_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_kode);
            groupBox1.Location = new Point(18, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(375, 60);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Kode Booking";
            // 
            // txt_kode
            // 
            txt_kode.Location = new Point(6, 22);
            txt_kode.Name = "txt_kode";
            txt_kode.Size = new Size(363, 23);
            txt_kode.TabIndex = 0;
            txt_kode.TextChanged += txt_kode_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(18, 11);
            label2.Name = "label2";
            label2.Size = new Size(85, 21);
            label2.TabIndex = 2;
            label2.Text = "Payments";
            // 
            // Kasir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_content);
            Controls.Add(panel1);
            Name = "Kasir";
            Size = new Size(1184, 761);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel_content.ResumeLayout(false);
            panel_content.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button4;
        private Label txt_role;
        private Label txt_username;
        private Label label1;
        private Panel panel_content;
        private Button confirm_kode;
        private GroupBox groupBox1;
        private TextBox txt_kode;
        private Label label2;
        private GroupBox groupBox3;
        private Label label8;
        private TextBox txt_total;
        private Label label7;
        private GroupBox groupBox2;
        private TextBox txt_end;
        private Label label6;
        private TextBox txt_start;
        private Label label5;
        private TextBox txt_space;
        private Label label4;
        private TextBox txt_pelanggan;
        private Label label3;
        private Button btn_qr;
        private Button btn_confirm;
        private ComboBox txt_method;
    }
}
