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
using WorkingSpace.Data;
using WorkingSpace.Forms.PelangganUI;
using WorkingSpace.Models;

namespace WorkingSpace.Forms
{
    public partial class Kasir : UserControl
    {
        private DataConnection _Context;
        private User _user;
        private Booking _booking;
        public Kasir(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
            txt_username.Text = _user.Name;
            txt_role.Text = _user.Role;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                FindForm().Close();
                LoginForm form = new LoginForm();
                form.Show();
            }
        }

        private void txt_role_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            QrCode form = new QrCode();
            form.ShowDialog();
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void confirm_kode_Click(object sender, EventArgs e)
        {
            string kode = txt_kode.Text;

            if(String.IsNullOrEmpty(kode))
            {
                MessageBox.Show("Harap isi kode booking kode");
                return;
            }

            _booking = _Context.Bookings
                .Include(b => b.User)
                .Include(b => b.Space)
                .FirstOrDefault(b => b.BookingKode == kode); 

            if(_booking != null)
            {
                txt_pelanggan.Text = _booking.User.Name;
                txt_space.Text = _booking.Space.Name;
                txt_start.Text = _booking.StartTime.ToString();
                txt_end.Text = _booking.EndTime.ToString();
                
                var duraasi = (_booking.EndTime - _booking.StartTime).TotalHours;
                decimal total = (decimal)duraasi * (_booking.Space.Price ?? 0);
                txt_total.Text = total.ToString("N0");
            }

            else
            {
                MessageBox.Show("Kode booking tidak di temukan");
                clearform();
            }
        }

        private void clearform()
        {
            _booking = null;
            txt_kode.Clear();
            txt_pelanggan.Clear();
            txt_space.Clear();
            txt_start.Clear();
            txt_end.Clear();
            txt_total.Clear();
            txt_method.SelectedIndex = -1;
        }

        private void txt_kode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_pelanggan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_space_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_start_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_end_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_method_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (_booking == null)
            {
                MessageBox.Show("Mohon maasukan Kode Booking terlebih dahulu");
                return;
            }

            if (txt_method.SelectedIndex == -1)
            {
                MessageBox.Show("Mohon masaukan metode pemaabayaran");
                return;
            }

            if(_booking != null)
            {
                try
                {
                    Payment newPay = new Payment
                    {
                        BookingId = _booking.BookingId,
                        PaymentDate = DateTime.Now,
                        Amount = double.Parse(txt_total.Text.Replace(".", "")),
                        PaymentsMethod = txt_method.SelectedItem.ToString()
                    };

                    _Context.Payments.Add(newPay);
                    _Context.SaveChanges();

                    MessageBox.Show("pembayaaran berhasil");
                    clearform();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}
