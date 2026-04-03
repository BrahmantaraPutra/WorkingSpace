namespace WorkingSpace.Forms.AdminUI
{
    partial class Management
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            btn_save = new Button();
            btn_edit = new Button();
            btn_del = new Button();
            btn_cancel = new Button();
            btn_add = new Button();
            groupBox2 = new GroupBox();
            txt_pic = new PictureBox();
            label7 = new Label();
            txt_price = new TextBox();
            label6 = new Label();
            txt_type = new ComboBox();
            label5 = new Label();
            txt_capacity = new NumericUpDown();
            label4 = new Label();
            txt_location = new TextBox();
            label3 = new Label();
            txt_name = new TextBox();
            label2 = new Label();
            dg_space = new DataGridView();
            btn_management = new Button();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            txt_search = new TextBox();
            label12 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_pic).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_capacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dg_space).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 13);
            label1.Name = "label1";
            label1.Size = new Size(112, 21);
            label1.TabIndex = 1;
            label1.Text = "Management";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_save);
            groupBox1.Controls.Add(btn_edit);
            groupBox1.Controls.Add(btn_del);
            groupBox1.Controls.Add(btn_cancel);
            groupBox1.Controls.Add(btn_add);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txt_price);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txt_type);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txt_capacity);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txt_location);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_name);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(14, 351);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(466, 385);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Form Add Spaces";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.MediumAquamarine;
            btn_save.Location = new Point(303, 346);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(148, 33);
            btn_save.TabIndex = 16;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // btn_edit
            // 
            btn_edit.BackColor = Color.MediumAquamarine;
            btn_edit.Location = new Point(303, 232);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(148, 33);
            btn_edit.TabIndex = 15;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = false;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_del
            // 
            btn_del.BackColor = Color.MediumAquamarine;
            btn_del.Location = new Point(303, 271);
            btn_del.Name = "btn_del";
            btn_del.Size = new Size(148, 33);
            btn_del.TabIndex = 14;
            btn_del.Text = "Delete";
            btn_del.UseVisualStyleBackColor = false;
            btn_del.Click += btn_del_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(303, 310);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(148, 33);
            btn_cancel.TabIndex = 13;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_add
            // 
            btn_add.BackColor = Color.MediumAquamarine;
            btn_add.Location = new Point(303, 193);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(148, 33);
            btn_add.TabIndex = 12;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_add_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_pic);
            groupBox2.Location = new Point(73, 179);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(208, 139);
            groupBox2.TabIndex = 11;
            groupBox2.TabStop = false;
            // 
            // txt_pic
            // 
            txt_pic.Dock = DockStyle.Fill;
            txt_pic.Enabled = false;
            txt_pic.Image = Properties.Resources.addImage;
            txt_pic.Location = new Point(3, 19);
            txt_pic.Name = "txt_pic";
            txt_pic.Size = new Size(202, 117);
            txt_pic.SizeMode = PictureBoxSizeMode.Zoom;
            txt_pic.TabIndex = 0;
            txt_pic.TabStop = false;
            txt_pic.Click += txt_pic_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 179);
            label7.Name = "label7";
            label7.Size = new Size(31, 15);
            label7.TabIndex = 10;
            label7.Text = "Foto";
            // 
            // txt_price
            // 
            txt_price.Location = new Point(73, 142);
            txt_price.Name = "txt_price";
            txt_price.ReadOnly = true;
            txt_price.Size = new Size(378, 23);
            txt_price.TabIndex = 9;
            txt_price.KeyPress += txt_price_KeyPress;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 145);
            label6.Name = "label6";
            label6.Size = new Size(33, 15);
            label6.TabIndex = 8;
            label6.Text = "Price";
            // 
            // txt_type
            // 
            txt_type.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_type.Enabled = false;
            txt_type.FormattingEnabled = true;
            txt_type.Items.AddRange(new object[] { "Meeting Room", "Private Office", "Desk", "Outdor Room" });
            txt_type.Location = new Point(73, 113);
            txt_type.Name = "txt_type";
            txt_type.Size = new Size(378, 23);
            txt_type.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 116);
            label5.Name = "label5";
            label5.Size = new Size(32, 15);
            label5.TabIndex = 6;
            label5.Text = "Type";
            // 
            // txt_capacity
            // 
            txt_capacity.Enabled = false;
            txt_capacity.Location = new Point(73, 84);
            txt_capacity.Name = "txt_capacity";
            txt_capacity.Size = new Size(378, 23);
            txt_capacity.TabIndex = 5;
            txt_capacity.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 86);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 4;
            label4.Text = "Capacity";
            // 
            // txt_location
            // 
            txt_location.Location = new Point(73, 53);
            txt_location.Name = "txt_location";
            txt_location.ReadOnly = true;
            txt_location.Size = new Size(378, 23);
            txt_location.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 56);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Location";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(73, 25);
            txt_name.Name = "txt_name";
            txt_name.ReadOnly = true;
            txt_name.Size = new Size(378, 23);
            txt_name.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 28);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 0;
            label2.Text = "Name";
            // 
            // dg_space
            // 
            dg_space.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_space.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_space.Location = new Point(14, 57);
            dg_space.Name = "dg_space";
            dg_space.Size = new Size(947, 272);
            dg_space.TabIndex = 3;
            dg_space.CellClick += dg_space_CellClick;
            dg_space.CellContentClick += dg_space_CellContentClick;
            // 
            // btn_management
            // 
            btn_management.BackColor = Color.MediumAquamarine;
            btn_management.Location = new Point(507, 394);
            btn_management.Name = "btn_management";
            btn_management.Size = new Size(148, 33);
            btn_management.TabIndex = 16;
            btn_management.Text = "Room Management";
            btn_management.UseVisualStyleBackColor = false;
            btn_management.Click += btn_management_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(507, 351);
            label9.Name = "label9";
            label9.Size = new Size(206, 21);
            label9.TabIndex = 17;
            label9.Text = "Go to Room Management";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(507, 376);
            label10.Name = "label10";
            label10.Size = new Size(0, 15);
            label10.TabIndex = 18;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(689, 31);
            label11.Name = "label11";
            label11.Size = new Size(42, 15);
            label11.TabIndex = 19;
            label11.Text = "Search";
            // 
            // txt_search
            // 
            txt_search.Location = new Point(737, 28);
            txt_search.Name = "txt_search";
            txt_search.Size = new Size(225, 23);
            txt_search.TabIndex = 20;
            txt_search.TextChanged += txt_search_TextChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(507, 376);
            label12.Name = "label12";
            label12.Size = new Size(263, 15);
            label12.TabIndex = 21;
            label12.Text = "Before click button please select Space from grid";
            // 
            // Management
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label12);
            Controls.Add(txt_search);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(btn_management);
            Controls.Add(dg_space);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "Management";
            Size = new Size(984, 761);
            Load += Management_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)txt_pic).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_capacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dg_space).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label label1;
        private GroupBox groupBox1;
        private Label label2;
        private Button btn_cancel;
        private Button btn_add;
        private GroupBox groupBox2;
        private PictureBox txt_pic;
        private Label label7;
        private TextBox txt_price;
        private Label label6;
        private ComboBox txt_type;
        private Label label5;
        private NumericUpDown txt_capacity;
        private Label label4;
        private TextBox txt_location;
        private Label label3;
        private TextBox txt_name;
        private Button btn_edit;
        private Button btn_del;
        private DataGridView dg_space;
        private Button btn_management;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox txt_search;
        private Label label12;
        private Button btn_save;
    }
}
