namespace WorkingSpace.Forms
{
    partial class RegisterForm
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
            linkregis = new LinkLabel();
            button1 = new Button();
            checkBox1 = new CheckBox();
            txt_confirm = new TextBox();
            label3 = new Label();
            txt_email = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txt_phone = new TextBox();
            label4 = new Label();
            txt_name = new TextBox();
            label5 = new Label();
            txt_password = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // linkregis
            // 
            linkregis.AutoSize = true;
            linkregis.Location = new Point(12, 314);
            linkregis.Name = "linkregis";
            linkregis.Size = new Size(34, 15);
            linkregis.TabIndex = 15;
            linkregis.TabStop = true;
            linkregis.Text = "login";
            linkregis.LinkClicked += linkregis_LinkClicked;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumAquamarine;
            button1.Location = new Point(12, 404);
            button1.Name = "button1";
            button1.Size = new Size(337, 36);
            button1.TabIndex = 14;
            button1.Text = "REGISTER";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(241, 314);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(108, 19);
            checkBox1.TabIndex = 13;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // txt_confirm
            // 
            txt_confirm.Location = new Point(12, 285);
            txt_confirm.Name = "txt_confirm";
            txt_confirm.Size = new Size(337, 23);
            txt_confirm.TabIndex = 12;
            txt_confirm.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 267);
            label3.Name = "label3";
            label3.Size = new Size(104, 15);
            label3.TabIndex = 11;
            label3.Text = "Confirm Password";
            // 
            // txt_email
            // 
            txt_email.Location = new Point(12, 197);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(337, 23);
            txt_email.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 179);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 9;
            label2.Text = "Email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(79, 11);
            label1.Name = "label1";
            label1.Size = new Size(202, 37);
            label1.TabIndex = 8;
            label1.Text = "WorkingSpace";
            // 
            // txt_phone
            // 
            txt_phone.Location = new Point(12, 150);
            txt_phone.Name = "txt_phone";
            txt_phone.Size = new Size(337, 23);
            txt_phone.TabIndex = 17;
            txt_phone.KeyPress += txt_phone_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(88, 15);
            label4.TabIndex = 16;
            label4.Text = "Phone Number";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(12, 102);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(337, 23);
            txt_name.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 84);
            label5.Name = "label5";
            label5.Size = new Size(39, 15);
            label5.TabIndex = 18;
            label5.Text = "Name";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(12, 241);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(337, 23);
            txt_password.TabIndex = 21;
            txt_password.UseSystemPasswordChar = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 223);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 20;
            label6.Text = "Password";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 450);
            Controls.Add(txt_password);
            Controls.Add(label6);
            Controls.Add(txt_name);
            Controls.Add(label5);
            Controls.Add(txt_phone);
            Controls.Add(label4);
            Controls.Add(linkregis);
            Controls.Add(button1);
            Controls.Add(checkBox1);
            Controls.Add(txt_confirm);
            Controls.Add(label3);
            Controls.Add(txt_email);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel linkregis;
        private Button button1;
        private CheckBox checkBox1;
        private TextBox txt_confirm;
        private Label label3;
        private TextBox txt_email;
        private Label label2;
        private Label label1;
        private TextBox txt_phone;
        private Label label4;
        private TextBox txt_name;
        private Label label5;
        private TextBox txt_password;
        private Label label6;
    }
}