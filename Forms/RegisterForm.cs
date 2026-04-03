using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkingSpace.Data;
using WorkingSpace.Models;

namespace WorkingSpace.Forms
{
    public partial class RegisterForm : Form
    {
        private DataConnection _Context;

        public RegisterForm()
        {
            _Context = new DataConnection();
            InitializeComponent();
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

        private void linkregis_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm form = new LoginForm();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String email = txt_email.Text;
            String password = txt_password.Text;
            String name = txt_name.Text;
            String phone = txt_phone.Text;
            String ConfirmPassword = txt_confirm.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(password) || String.IsNullOrEmpty(name) || String.IsNullOrEmpty(phone) || String.IsNullOrEmpty(ConfirmPassword))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            var Userexist = _Context.Users.FirstOrDefault(u => u.Email == email);

            if (Userexist != null)
            {
                MessageBox.Show("Email sudah terdaftar");
                return;
            }

            if (password != ConfirmPassword)
            {
                MessageBox.Show("Konfirmasi password anda salah");
                return;
            }

            if (Userexist == null)
            {
                User user = new User
                {
                    Name = name,
                    Email = email,
                    PhoneNumber = phone,
                    Password = password,
                    Role = "pelanggan"
                };

                _Context.Users.Add(user);
                _Context.SaveChanges();
                MessageBox.Show("Registrasi behasil! Selamat datang di WorkingSpace " + user.Name);
                MainForm form = new MainForm(user);
                form.Show();
                this.Hide();
            }
        }

        private void txt_phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
