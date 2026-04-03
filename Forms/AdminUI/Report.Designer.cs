namespace WorkingSpace.Forms.AdminUI
{
    partial class Report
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            date_start = new DateTimePicker();
            label2 = new Label();
            label3 = new Label();
            date_end = new DateTimePicker();
            chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label9 = new Label();
            btn_export = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(14, 14);
            label1.Name = "label1";
            label1.Size = new Size(61, 21);
            label1.TabIndex = 2;
            label1.Text = "Report";
            // 
            // date_start
            // 
            date_start.Location = new Point(14, 73);
            date_start.Name = "date_start";
            date_start.Size = new Size(200, 23);
            date_start.TabIndex = 3;
            date_start.ValueChanged += date_start_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 55);
            label2.Name = "label2";
            label2.Size = new Size(61, 15);
            label2.TabIndex = 4;
            label2.Text = "Start Time";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(288, 55);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 6;
            label3.Text = "End Time";
            // 
            // date_end
            // 
            date_end.Location = new Point(288, 73);
            date_end.Name = "date_end";
            date_end.Size = new Size(200, 23);
            date_end.TabIndex = 5;
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chart1.Legends.Add(legend1);
            chart1.Location = new Point(14, 111);
            chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chart1.Series.Add(series1);
            chart1.Size = new Size(766, 326);
            chart1.TabIndex = 7;
            chart1.Text = "laporan";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(14, 460);
            label9.Name = "label9";
            label9.Size = new Size(175, 21);
            label9.TabIndex = 18;
            label9.Text = "Export report to Excel";
            // 
            // btn_export
            // 
            btn_export.BackColor = Color.MediumAquamarine;
            btn_export.Location = new Point(14, 484);
            btn_export.Name = "btn_export";
            btn_export.Size = new Size(175, 42);
            btn_export.TabIndex = 19;
            btn_export.Text = "Export";
            btn_export.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumAquamarine;
            button1.Location = new Point(687, 55);
            button1.Name = "button1";
            button1.Size = new Size(93, 42);
            button1.TabIndex = 20;
            button1.Text = "Filter";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Report
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(btn_export);
            Controls.Add(label9);
            Controls.Add(chart1);
            Controls.Add(label3);
            Controls.Add(date_end);
            Controls.Add(label2);
            Controls.Add(date_start);
            Controls.Add(label1);
            Name = "Report";
            Size = new Size(984, 761);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker date_start;
        private Label label2;
        private Label label3;
        private DateTimePicker date_end;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private Label label9;
        private Button btn_export;
        private Button button1;
    }
}
