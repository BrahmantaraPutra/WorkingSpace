using DocumentFormat.OpenXml.Office.PowerPoint.Y2021.M06.Main;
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

namespace WorkingSpace.Forms
{
    public partial class AdminCS : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public AdminCS(User user)
        {
            InitializeComponent();
            _user = user;
            _Context = new DataConnection();
            txt_role.Text = _user.Role;
            txt_username.Text = _user.Name;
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

        private void setActiver(Button aktif)
        {
            btn_das.BackColor = Color.White;
            btn_das.ForeColor = Color.Black;
            btn_mana.BackColor = Color.White;
            btn_mana.ForeColor = Color.Black;
            btn_report.BackColor = Color.White;
            btn_report.ForeColor = Color.Black;

            aktif.BackColor = Color.Black;
            aktif.ForeColor = Color.White;
        }

        private void Navigasi(UserControl navigasi)
        {
            if (content.Controls.Count > 0)
            {
                content.Controls[0].Dispose();
                content.Controls.Clear();
            }
            navigasi.Dock = DockStyle.Fill;
            content.Controls.Add(navigasi);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            setActiver(btn_das);
            Navigasi(new AdminUI.Dashboard());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            setActiver(btn_mana);
            Navigasi(new AdminUI.Management()); 
        }

        private void button3_Click(object sender, EventArgs e)
        {
            setActiver(btn_report);
            Navigasi(new AdminUI.Report());
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void content_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
