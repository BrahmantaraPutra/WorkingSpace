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
using WorkingSpace.Models;
using MailKit;
using Mailtrap;
using Microsoft.EntityFrameworkCore;

namespace WorkingSpace.Forms.AdminUI
{
    public partial class BookingManagement : Form
    {
        private DataConnection _Context;
        private Booking _selectedId;

        public BookingManagement()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void LoadData()
        {
            DateTime filterDate = filter_date.Value.Date;

            var data = _Context.Bookings
                    .Include(b => b.Space)
                    .Include(b => b.User)
                    .Where(b => b.StartTime.Date == filterDate)
                    .OrderByDescending(b => b.BookingId)
                    .ToList()
                    .Select(b => new
                    {
                        Id = b.BookingId,
                        Space = b.Space?.Name ?? "N/A", 
                        User = b.User?.Name ?? "N/A",
                        Email = b.User?.Email ?? "N/A",
                        BookingKode = b.BookingKode,
                        Mulai = b.StartTime.ToString("dd/MM/yyyy HH:00"),
                        Selesai = b.EndTime.ToString("dd/MM/yyyy HH:00"),
                        Status = b.Status
                    }).ToList();

            dg_order.DataSource = data;

        }

        private void Sendmail(string email, string status, string bookingkode)
        {
            var message = new MimeKit.MimeMessage();
            message.From.Add(new MimeKit.MailboxAddress("WorkingSpace Admin", "admin@workingspace.com"));
            message.To.Add(new MimeKit.MailboxAddress("", email));
            message.Subject = "Update Status Reservasi - " + bookingkode;

            var bodyBuilder = new MimeKit.BodyBuilder();
            string isiPesan = status.ToLower() == "confirmed"
                ? $"Selamat! Reservasi {bookingkode} Anda DITERIMA."
                : $"Mohon maaf, reservasi {bookingkode} Anda DITOLAK.";

            bodyBuilder.HtmlBody = $"<h3>Update Status Booking</h3><p>{isiPesan}</p>";
            message.Body = bodyBuilder.ToMessageBody();

            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                try
                {
                    client.Connect("sandbox.smtp.mailtrap.io", 587, MailKit.Security.SecureSocketOptions.StartTls);
                    client.Authenticate("brahmantaraputraw@gmail.com", "Brahmantara07.");

                    client.Send(message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal kirim email: " + ex.Message);
                }
                finally
                {
                    if (client.IsConnected)
                    {
                        client.Disconnect(true);
                    }
                }
            }
        }

        private void dg_order_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BookingManagement_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Pilih data booking terlebih dahulu!");
                return;
            }

            this.Cursor = Cursors.WaitCursor;

            try
            {
                string newStatus = txt_status.Text;

                _selectedId.Status = newStatus;
                _Context.SaveChanges();

                string email = _selectedId.User?.Email;
                string bookingkodde = _selectedId.BookingKode;

                if (!string.IsNullOrEmpty(email))
                {
                    Sendmail(email, newStatus, bookingkodde);
                }

                MessageBox.Show("Status berhasil diperbarui. Notifikasi telah dikirim ke Mailtrap.");
                LoadData();
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            _selectedId = null;
            txt_status.SelectedIndex = -1;
            txt_status.Text = "";
        }

        private void txt_status_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void filter_date_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dg_order_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = (int)dg_order.Rows[e.RowIndex].Cells["Id"].Value;
                _selectedId = _Context.Bookings.Include(b => b.User).FirstOrDefault(b => b.BookingId == id);

                if (_selectedId != null)
                {
                    txt_status.Text = _selectedId.Status;
                }
            }
        }
    }
}