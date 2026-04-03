namespace WorkingSpace.Forms.AdminUI
{
    partial class BookingManagement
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
            dg_order = new DataGridView();
            filter_date = new DateTimePicker();
            groupBox1 = new GroupBox();
            btn_cancel = new Button();
            btn_save = new Button();
            txt_status = new ComboBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dg_order).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(159, 21);
            label1.TabIndex = 1;
            label1.Text = "Order Management";
            // 
            // dg_order
            // 
            dg_order.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_order.Location = new Point(12, 45);
            dg_order.Name = "dg_order";
            dg_order.Size = new Size(813, 312);
            dg_order.TabIndex = 2;
            dg_order.CellClick += dg_order_CellClick;
            dg_order.CellContentClick += dg_order_CellContentClick;
            // 
            // filter_date
            // 
            filter_date.Location = new Point(625, 8);
            filter_date.Name = "filter_date";
            filter_date.Size = new Size(200, 23);
            filter_date.TabIndex = 3;
            filter_date.ValueChanged += filter_date_ValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_cancel);
            groupBox1.Controls.Add(btn_save);
            groupBox1.Controls.Add(txt_status);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 363);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(325, 98);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Action";
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(123, 57);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(95, 33);
            btn_cancel.TabIndex = 14;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.MediumAquamarine;
            btn_save.Location = new Point(224, 57);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(95, 33);
            btn_save.TabIndex = 13;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // txt_status
            // 
            txt_status.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_status.FormattingEnabled = true;
            txt_status.Items.AddRange(new object[] { "confirmed", "cancelled" });
            txt_status.Location = new Point(51, 28);
            txt_status.Name = "txt_status";
            txt_status.Size = new Size(268, 23);
            txt_status.TabIndex = 1;
            txt_status.SelectedIndexChanged += txt_status_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 31);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Status";
            // 
            // BookingManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(837, 518);
            Controls.Add(groupBox1);
            Controls.Add(filter_date);
            Controls.Add(dg_order);
            Controls.Add(label1);
            Name = "BookingManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BookingManagement";
            Load += BookingManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dg_order).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private DataGridView dg_order;
        private DateTimePicker filter_date;
        private GroupBox groupBox1;
        private ComboBox txt_status;
        private Label label2;
        private Button btn_cancel;
        private Button btn_save;
    }
}