using DocumentFormat.OpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkingSpace.Data;
using WorkingSpace.Models;

namespace WorkingSpace.Forms.KasirUI
{
    public partial class BookingForm : Form
    {
        private DataConnection _Context;
        private int _SpaceId;
        private decimal _HourlyPrice;
        private User _user;
        public BookingForm(int spaceId, User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _SpaceId = spaceId;
            _user = user;
        }

        private void loaddata()
        {
            var query = _Context.Spaces.FirstOrDefault(s => s.SpaceId == _SpaceId);

            if (query != null)
            {
                _HourlyPrice = query.Price ?? 0;
                txt_name.Text = query.Name;
                txt_location.Text = query.Location;
                txt_price.Text = query.Price?.ToString("N0");
                txt_type.Text = query.Type;
                hitungToal();

                if (query.Foto != null && query.Foto.Length > 0)
                {
                    using (var ms = new System.IO.MemoryStream(query.Foto))
                    {
                        txt_pic.Image = Image.FromStream(ms);
                        txt_pic.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }

                else
                {
                    txt_pic.Image = null;
                }
            }
        }

        private void hitungToal()
        {
            DateTime Start = date_start.Value;
            DateTime End = date_end.Value;

            if (End > Start)
            {
                TimeSpan durasi = End - Start;

                double totalJam = Math.Ceiling(durasi.TotalHours);

                if (totalJam <= 0) totalJam = 1;
                decimal totalHarga = _HourlyPrice * (decimal)totalJam;
                txt_total.Text = totalHarga.ToString("N0");
            }

            else
            {
                txt_total.Text = "0";
            }
        }


        private void BookingForm_Load(object sender, EventArgs e)
        {
            loaddata();
        }

        private void daate_start_ValueChanged(object sender, EventArgs e)
        {
            hitungToal();
        }

        private void date_end_ValueChanged(object sender, EventArgs e)
        {
            hitungToal();
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (date_end.Value <= date_start.Value)
                {
                    MessageBox.Show("Waktu selesaai harus melebihi waktu mulai");
                    return;
                }
                string kodeBooking = "BK-" + DateTime.Now.ToString("yyyyMMddHHmm");

                var newBooking = new Booking
                {
                    SpaceId = _SpaceId,
                    UserId = _user.UserId,
                    BookingKode = kodeBooking,
                    StartTime = date_start.Value,
                    EndTime = date_end.Value,
                    Status = "pending"
                };

                _Context.Bookings.Add(newBooking);
                _Context.SaveChanges();
                MessageBox.Show("Behasil melakukan pengajuan Reservasi, mohon menunggu konfirmasi kami di Email", "Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }catch(Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
