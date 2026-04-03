namespace WorkingSpace.Forms.KasirUI
{
    partial class ShowSpaces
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
            txt_pic = new PictureBox();
            txt_name = new Label();
            txt_type = new Label();
            txt_location = new Label();
            txt_price = new Label();
            button1 = new Button();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)txt_pic).BeginInit();
            SuspendLayout();
            // 
            // txt_pic
            // 
            txt_pic.Location = new Point(3, 3);
            txt_pic.Name = "txt_pic";
            txt_pic.Size = new Size(228, 135);
            txt_pic.TabIndex = 0;
            txt_pic.TabStop = false;
            // 
            // txt_name
            // 
            txt_name.AutoSize = true;
            txt_name.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_name.Location = new Point(256, 18);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(129, 25);
            txt_name.TabIndex = 1;
            txt_name.Text = "Spaces Name";
            // 
            // txt_type
            // 
            txt_type.AutoSize = true;
            txt_type.Location = new Point(256, 3);
            txt_type.Name = "txt_type";
            txt_type.Size = new Size(30, 15);
            txt_type.TabIndex = 2;
            txt_type.Text = "type";
            // 
            // txt_location
            // 
            txt_location.AutoSize = true;
            txt_location.Location = new Point(256, 43);
            txt_location.Name = "txt_location";
            txt_location.Size = new Size(50, 15);
            txt_location.TabIndex = 3;
            txt_location.Text = "location";
            // 
            // txt_price
            // 
            txt_price.AutoSize = true;
            txt_price.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_price.Location = new Point(256, 123);
            txt_price.Name = "txt_price";
            txt_price.Size = new Size(35, 15);
            txt_price.TabIndex = 4;
            txt_price.Text = "Price";
            // 
            // button1
            // 
            button1.BackColor = Color.MediumAquamarine;
            button1.Location = new Point(618, 103);
            button1.Name = "button1";
            button1.Size = new Size(179, 35);
            button1.TabIndex = 5;
            button1.Text = "BOOKING";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveBorder;
            panel1.Location = new Point(3, 144);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 2);
            panel1.TabIndex = 6;
            // 
            // ShowSpaces
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(button1);
            Controls.Add(txt_price);
            Controls.Add(txt_location);
            Controls.Add(txt_type);
            Controls.Add(txt_name);
            Controls.Add(txt_pic);
            Name = "ShowSpaces";
            Size = new Size(800, 150);
            Load += ShowSpaces_Load;
            ((System.ComponentModel.ISupportInitialize)txt_pic).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox txt_pic;
        private Label txt_name;
        private Label txt_type;
        private Label txt_location;
        private Label txt_price;
        private Button button1;
        private Panel panel1;
    }
}
