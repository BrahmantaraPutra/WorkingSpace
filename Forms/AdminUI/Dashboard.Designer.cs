namespace WorkingSpace.Forms.AdminUI
{
    partial class Dashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series7 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series8 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series9 = new System.Windows.Forms.DataVisualization.Charting.Series();
            label1 = new Label();
            filter_date = new DateTimePicker();
            groupBox1 = new GroupBox();
            chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label2 = new Label();
            dg_order = new DataGridView();
            button1 = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dg_order).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 11);
            label1.Name = "label1";
            label1.Size = new Size(93, 21);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // filter_date
            // 
            filter_date.CustomFormat = "MM";
            filter_date.Format = DateTimePickerFormat.Custom;
            filter_date.Location = new Point(384, 35);
            filter_date.Name = "filter_date";
            filter_date.Size = new Size(200, 23);
            filter_date.TabIndex = 1;
            filter_date.ValueChanged += filter_date_ValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chart);
            groupBox1.Location = new Point(16, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(568, 292);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            // 
            // chart
            // 
            chartArea3.Name = "ChartArea1";
            chart.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chart.Legends.Add(legend3);
            chart.Location = new Point(6, 22);
            chart.Name = "chart";
            series7.BorderWidth = 3;
            series7.ChartArea = "ChartArea1";
            series7.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series7.Legend = "Legend1";
            series7.Name = "Series1";
            series8.BorderWidth = 3;
            series8.ChartArea = "ChartArea1";
            series8.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series8.Legend = "Legend1";
            series8.Name = "Series2";
            series9.BorderWidth = 3;
            series9.ChartArea = "ChartArea1";
            series9.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series9.Legend = "Legend1";
            series9.Name = "Series3";
            chart.Series.Add(series7);
            chart.Series.Add(series8);
            chart.Series.Add(series9);
            chart.Size = new Size(556, 264);
            chart.TabIndex = 0;
            chart.Text = "Laporan Bulanan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 378);
            label2.Name = "label2";
            label2.Size = new Size(109, 21);
            label2.TabIndex = 3;
            label2.Text = "Recent Order";
            // 
            // dg_order
            // 
            dg_order.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_order.Location = new Point(16, 402);
            dg_order.Name = "dg_order";
            dg_order.Size = new Size(562, 285);
            dg_order.TabIndex = 4;
            dg_order.CellContentClick += dg_order_CellContentClick;
            // 
            // button1
            // 
            button1.Location = new Point(467, 693);
            button1.Name = "button1";
            button1.Size = new Size(111, 29);
            button1.TabIndex = 5;
            button1.Text = "Kelola Order";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button1);
            Controls.Add(dg_order);
            Controls.Add(label2);
            Controls.Add(groupBox1);
            Controls.Add(filter_date);
            Controls.Add(label1);
            Name = "Dashboard";
            Size = new Size(984, 761);
            Load += Dashboard_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart).EndInit();
            ((System.ComponentModel.ISupportInitialize)dg_order).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker filter_date;
        private GroupBox groupBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
        private Label label2;
        private DataGridView dg_order;
        private Button button1;
    }
}
