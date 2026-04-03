using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;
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
    public partial class Dashboard : UserControl
    {
        private DataConnection _Context;
        public Dashboard()
        {
            InitializeComponent();
            _Context = new DataConnection();
            setupChart();
        }

        private void setupChart()
        {
            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Titles.Add("Statistik Penyewaan Jenis Space");

            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("JenisSpace");

       
            series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series.IsValueShownAsLabel = true;
            series.MarkerStyle = MarkerStyle.Circle; 
            series.BorderWidth = 3;

            chart.Series.Add(series);

        }

        private void loadchart()
        {
            var dataa = _Context.Bookings
                .Include(b => b.Space)
                .Where(b => b.Space != null) 
                .GroupBy(b => b.Space.Name)
                .Select(g => new
        {
            SpaceName = g.Key,
            TotalCount = g.Count()
        })
                .OrderBy(x => x.SpaceName) 
                .ToList();
            if (chart.Series.Count > 0)
            {
                chart.Series["JenisSpace"].Points.Clear();

                foreach (var item in dataa)
                {
                    chart.Series["JenisSpace"].Points.AddXY(item.SpaceName, item.TotalCount);
                }
            }
        }

        private void LoadData()
        {
            var recent = _Context.Bookings
                    .Include(b => b.Space)
                    .Include(b => b.User)
                    .OrderByDescending(b => b.BookingId)
                    .Take(10)
                    .ToList()
                    .Select(b => new
                    {
                        Id = b.BookingId,
                        Space = b.Space.Name,
                        User = b.User.Name,
                        Mulai = b.StartTime.ToString("dd/MM/yyyy HH:00"),
                        Selesai = b.EndTime.ToString("dd/MM/yyyy HH:00"),
                        Status = b.Status
                    }).ToList();

            dg_order.DataSource = recent;
        }

        private void dg_order_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadData();
            loadchart();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BookingManagement form = new BookingManagement();
            form.ShowDialog();
        }

        private void filter_date_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
