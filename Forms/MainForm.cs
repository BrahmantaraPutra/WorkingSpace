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
    public partial class MainForm : Form
    {
        private DataConnection _Context;
        private User _CurrentUser;
        public MainForm(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _CurrentUser = user;
        }

        private void Content (UserControl content)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }

            content.Dock = DockStyle.Fill;
            panel_content.Controls.Add(content);
        }


        private void MainForm_Load(object sender, EventArgs e)
        {
            if (_CurrentUser != null)
            {
                switch (_CurrentUser.Role.ToLower())
                {
                    case "admin":
                        Content(new AdminCS(_CurrentUser));
                        break;
                    case "kasir":
                        Content(new Kasir(_CurrentUser));
                        break;
                    case "pelanggan":
                        Content(new Pelanggan(_CurrentUser));
                        break;
                    default:
                        MessageBox.Show("Role tidak dikenali. Tidak dapat menampilkan konten.");
                        this.Close();
                        break;
                }
            }
        }

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
