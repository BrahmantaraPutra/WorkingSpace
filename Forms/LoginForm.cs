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
    public partial class LoginForm : Form
    {
        private DataConnection _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txt_password.UseSystemPasswordChar = false;
            }
            else
            {
                txt_password.UseSystemPasswordChar = true;
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            String email = txt_email.Text;
            String password = txt_password.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            var user = _Context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                MessageBox.Show("Login berhasil! Selamat datang di WorkingSpace " + user.Name);
                MainForm mainForm = new MainForm(user);
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email atau password salah");
            }

        }

        private void linkregis_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.Show();
            this.Hide();
        }
    }
}
