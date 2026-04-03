using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using WorkingSpace.Data;
using WorkingSpace.Models;

namespace WorkingSpace.Forms.AdminUI
{
    public partial class Report : UserControl
    {
        private DataConnection _Context;
        public Report()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void setupChart()
        {
            chart1.Series.Clear();
            var series = new Series("Pendapatan");
            series.ChartType = SeriesChartType.Column;
            chart1.Series.Add(series);
        }

        private void date_start_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            setupChart();

            DateTime start = date_start.Value.Date;
            DateTime end = date_end.Value.Date.AddDays(1).AddTicks(-1);

            var filterdata = _Context.Payments
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .ToList();

            var grouping = filterdata
                .GroupBy(p => p.PaymentDate.Value.Date)
                .Select(g => new
                {
                    Tanggal = g.Key.ToString("dd/MM/yyyy"),
                    TotalPendapatan = g.Sum(x => ((decimal)x.Amount))
                })
                .OrderBy(x => x.Tanggal)
                .ToList();

            chart1.Series["Pendapatan"].Points.Clear();

            foreach (var item in grouping)
            {
                chart1.Series["Pendapatan"].Points.AddXY(item.Tanggal, item.TotalPendapatan);
            }
                
        }
    }
}
