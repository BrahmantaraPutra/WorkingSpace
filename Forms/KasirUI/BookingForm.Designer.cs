namespace WorkingSpace.Forms.KasirUI
{
    partial class BookingForm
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
            label1 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            label2 = new Label();
            label3 = new Label();
            date_start = new DateTimePicker();
            date_end = new DateTimePicker();
            groupBox1 = new GroupBox();
            txt_price = new Label();
            txt_location = new Label();
            txt_type = new Label();
            txt_name = new Label();
            txt_pic = new PictureBox();
            label4 = new Label();
            txt_total = new TextBox();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            btn_confirm = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_pic).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(140, 21);
            label1.TabIndex = 2;
            label1.Text = "Confirm Booking";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 240);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 3;
            label2.Text = "Start Time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(253, 240);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 4;
            label3.Text = "End Time";
            // 
            // date_start
            // 
            date_start.CustomFormat = "dd/MM/yyyy HH:00";
            date_start.Format = DateTimePickerFormat.Custom;
            date_start.Location = new Point(12, 258);
            date_start.Name = "date_start";
            date_start.Size = new Size(200, 23);
            date_start.TabIndex = 5;
            date_start.ValueChanged += daate_start_ValueChanged;
            // 
            // date_end
            // 
            date_end.CustomFormat = "dd/MM/yyyy HH:00";
            date_end.Format = DateTimePickerFormat.Custom;
            date_end.Location = new Point(253, 258);
            date_end.Name = "date_end";
            date_end.Size = new Size(200, 23);
            date_end.TabIndex = 6;
            date_end.ValueChanged += date_end_ValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_price);
            groupBox1.Controls.Add(txt_location);
            groupBox1.Controls.Add(txt_type);
            groupBox1.Controls.Add(txt_name);
            groupBox1.Controls.Add(txt_pic);
            groupBox1.Location = new Point(12, 33);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(441, 187);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            // 
            // txt_price
            // 
            txt_price.AutoSize = true;
            txt_price.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_price.Location = new Point(218, 166);
            txt_price.Name = "txt_price";
            txt_price.Size = new Size(35, 15);
            txt_price.TabIndex = 5;
            txt_price.Text = "Price";
            // 
            // txt_location
            // 
            txt_location.AutoSize = true;
            txt_location.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_location.Location = new Point(218, 64);
            txt_location.Name = "txt_location";
            txt_location.Size = new Size(50, 15);
            txt_location.TabIndex = 3;
            txt_location.Text = "location";
            // 
            // txt_type
            // 
            txt_type.AutoSize = true;
            txt_type.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txt_type.Location = new Point(218, 24);
            txt_type.Name = "txt_type";
            txt_type.Size = new Size(30, 15);
            txt_type.TabIndex = 2;
            txt_type.Text = "type";
            // 
            // txt_name
            // 
            txt_name.AutoSize = true;
            txt_name.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_name.Location = new Point(218, 39);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(64, 25);
            txt_name.TabIndex = 1;
            txt_name.Text = "Name";
            // 
            // txt_pic
            // 
            txt_pic.Location = new Point(6, 22);
            txt_pic.Name = "txt_pic";
            txt_pic.Size = new Size(206, 159);
            txt_pic.TabIndex = 0;
            txt_pic.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 295);
            label4.Name = "label4";
            label4.Size = new Size(33, 15);
            label4.TabIndex = 8;
            label4.Text = "Total";
            // 
            // txt_total
            // 
            txt_total.Location = new Point(12, 313);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(200, 23);
            txt_total.TabIndex = 9;
            txt_total.TextChanged += txt_total_TextChanged;
            // 
            // btn_confirm
            // 
            btn_confirm.BackColor = Color.MediumAquamarine;
            btn_confirm.Location = new Point(13, 428);
            btn_confirm.Name = "btn_confirm";
            btn_confirm.Size = new Size(441, 35);
            btn_confirm.TabIndex = 10;
            btn_confirm.Text = "CONFIRM";
            btn_confirm.UseVisualStyleBackColor = false;
            btn_confirm.Click += btn_confirm_Click;
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(466, 472);
            Controls.Add(btn_confirm);
            Controls.Add(txt_total);
            Controls.Add(label4);
            Controls.Add(groupBox1);
            Controls.Add(date_end);
            Controls.Add(date_start);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BookingForm";
            Load += BookingForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_pic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label label2;
        private Label label3;
        private DateTimePicker date_start;
        private DateTimePicker date_end;
        private GroupBox groupBox1;
        private Label txt_type;
        private Label txt_name;
        private PictureBox txt_pic;
        private Label txt_location;
        private Label txt_price;
        private Label label4;
        private TextBox txt_total;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Button btn_confirm;
    }
}