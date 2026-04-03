namespace WorkingSpace.Forms.AdminUI
{
    partial class Room_Management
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
            dg_room = new DataGridView();
            groupBox1 = new GroupBox();
            txt_num = new TextBox();
            label2 = new Label();
            btn_del = new Button();
            btn_add = new Button();
            btn_edit = new Button();
            btn_cancel = new Button();
            btn_import = new Button();
            label1 = new Label();
            label3 = new Label();
            btn_save = new Button();
            ((System.ComponentModel.ISupportInitialize)dg_room).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dg_room
            // 
            dg_room.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_room.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_room.Location = new Point(12, 42);
            dg_room.Name = "dg_room";
            dg_room.Size = new Size(709, 360);
            dg_room.TabIndex = 0;
            dg_room.CellClick += dg_room_CellClick;
            dg_room.CellContentClick += dg_room_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txt_num);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 408);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(329, 79);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            // 
            // txt_num
            // 
            txt_num.Location = new Point(6, 37);
            txt_num.Name = "txt_num";
            txt_num.ReadOnly = true;
            txt_num.Size = new Size(317, 23);
            txt_num.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 19);
            label2.Name = "label2";
            label2.Size = new Size(86, 15);
            label2.TabIndex = 0;
            label2.Text = "Room Number";
            // 
            // btn_del
            // 
            btn_del.BackColor = Color.MediumAquamarine;
            btn_del.Location = new Point(213, 493);
            btn_del.Name = "btn_del";
            btn_del.Size = new Size(97, 33);
            btn_del.TabIndex = 17;
            btn_del.Text = "Delete";
            btn_del.UseVisualStyleBackColor = false;
            btn_del.Click += btn_del_Click;
            // 
            // btn_add
            // 
            btn_add.BackColor = Color.MediumAquamarine;
            btn_add.Location = new Point(7, 493);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(97, 33);
            btn_add.TabIndex = 18;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = false;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.BackColor = Color.MediumAquamarine;
            btn_edit.Location = new Point(110, 493);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(97, 33);
            btn_edit.TabIndex = 19;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = false;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.BackColor = Color.MediumAquamarine;
            btn_cancel.Location = new Point(60, 532);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(97, 33);
            btn_cancel.TabIndex = 20;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = false;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_import
            // 
            btn_import.BackColor = Color.MediumAquamarine;
            btn_import.Location = new Point(357, 446);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(97, 33);
            btn_import.TabIndex = 21;
            btn_import.Text = "Import";
            btn_import.UseVisualStyleBackColor = false;
            btn_import.Click += btn_import_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(161, 21);
            label1.TabIndex = 2;
            label1.Text = "Room Management";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(357, 422);
            label3.Name = "label3";
            label3.Size = new Size(185, 21);
            label3.TabIndex = 22;
            label3.Text = "Import data form Excel";
            // 
            // btn_save
            // 
            btn_save.BackColor = Color.MediumAquamarine;
            btn_save.Location = new Point(163, 532);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(97, 33);
            btn_save.TabIndex = 23;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = false;
            btn_save.Click += btn_save_Click;
            // 
            // Room_Management
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(733, 577);
            Controls.Add(btn_save);
            Controls.Add(label3);
            Controls.Add(btn_import);
            Controls.Add(btn_cancel);
            Controls.Add(btn_edit);
            Controls.Add(btn_add);
            Controls.Add(btn_del);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(dg_room);
            Name = "Room_Management";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Room_Management";
            Load += Room_Management_Load;
            ((System.ComponentModel.ISupportInitialize)dg_room).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dg_room;
        private GroupBox groupBox1;
        private TextBox txt_num;
        private Label label2;
        private Button btn_del;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_cancel;
        private Button btn_import;
        private Label label1;
        private Label label3;
        private Button btn_save;
    }
}