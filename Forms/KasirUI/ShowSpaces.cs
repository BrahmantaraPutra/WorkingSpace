using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkingSpace.Data;
using WorkingSpace.Models;

namespace WorkingSpace.Forms.KasirUI
{
    public partial class ShowSpaces : UserControl
    {
        private DataConnection _Context;
        public int SpaceId { get; set; }
        public EventHandler<int> BookingCliked;
        public ShowSpaces()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        public void setData(int spaceId, string naame, string location, int capacity, string type, decimal price, byte[] foto = null)
        {
            this.SpaceId = spaceId;
            txt_name.Text = naame;
            txt_location.Text = location;
            txt_pic.SizeMode = PictureBoxSizeMode.Zoom;
            txt_price.Text = "Rp " + price.ToString("N0");
            txt_type.Text = type;

            if (foto != null && foto.Length > 0)
            {
                using (var ms = new System.IO.MemoryStream(foto))
                {
                    txt_pic.Image = Image.FromStream(ms);
                }
            }
        }

        private void ShowSpaces_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            BookingCliked?.Invoke(this, this.SpaceId);
        }
    }
}
