using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2013.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkingSpace.Data;
using WorkingSpace.Forms.AdminUI;
using WorkingSpace.Forms.KasirUI;
using WorkingSpace.Models;

namespace WorkingSpace.Forms
{
    public partial class Pelanggan : UserControl
    {
        private DataConnection _Context;
        private User _user;

        private int currentPage = 1;
        private int pageSize = 3;
        private int totalPages = 1;
        public Pelanggan(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            txt_username.Text = _user.Name;
            txt_role.Text = _user.Role;
        }

        private void content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadRoom()
        {
            foreach (Control crtl in content.Controls)
            {
                crtl.Dispose();
            }

            content.Controls.Clear();

            try
            {
                var query = _Context.Spaces.AsQueryable();

                int totalData = query.Count();
                totalPages = (int)Math.Ceiling((double)totalData / pageSize);
                if (totalPages == 0) totalPages = 1;

                var pageData = query.OrderBy(s => s.Name)
                                    .Skip((currentPage - 1) * pageSize)
                                    .Take(pageSize)
                                    .ToList();

                foreach (var item in pageData)
                {
                    ShowSpaces card = new ShowSpaces();

                    card.setData(
                        item.SpaceId,
                        item.Name,
                        item.Location,
                        item.Capacity,
                        item.Type,
                        item.Price ?? 0,
                        item.Foto
                        );

                    card.BookingCliked += (s, SpaceId) =>
                    {
                        HandleSpaceSelection(SpaceId);
                    };

                    content.Controls.Add(card);
                    card.Dock = DockStyle.Top;
                }

                txt_page.Text = $"{currentPage} / {totalPages}";

                btn_back.Enabled = currentPage > 1;
                btn_next.Enabled = currentPage < totalPages;
            }

            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        private void HandleSpaceSelection(int spaceId)
        {
            BookingForm form = new BookingForm(spaceId, _user);
            form.ShowDialog();
            LoadRoom();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadRoom();
            }
        }

        private void txt_page_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadRoom();
            }
        }

        private void Pelanggan_Load(object sender, EventArgs e)
        {
            LoadRoom();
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

        private void content_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
