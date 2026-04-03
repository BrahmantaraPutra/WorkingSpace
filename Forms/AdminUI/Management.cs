using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WorkingSpace.Data;
using WorkingSpace.Models;

namespace WorkingSpace.Forms.AdminUI
{
    public partial class Management : UserControl
    {
        private DataConnection _Context;
        private String _Mode = "";
        private int _Id = 0;
        public Management()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void loadData(String search = "")
        {
            var query = _Context.Spaces.AsQueryable();

            if (!String.IsNullOrEmpty(search))
            {
                query = query.Where(s => s.Name.Contains(search) || s.Type.Contains(search));
            }

            dg_space.DataSource = query.Select(s => new
            {
                s.SpaceId,
                s.Name,
                s.Type,
                s.Location,
                s.Capacity
            }).ToList();

            if (dg_space.Columns[0] != null)
            {
                dg_space.Columns[0].Visible = false;
            }
        }

        private void setMode(bool write)
        {
            txt_name.ReadOnly = !write;
            txt_location.ReadOnly = !write;
            txt_capacity.Enabled = write;
            txt_pic.Enabled = write;
            txt_price.ReadOnly = !write;
            txt_type.Enabled = write;

            btn_add.Enabled = !write;
            btn_cancel.Enabled = write;
            btn_del.Enabled = !write && _Id != 0;
            btn_edit.Enabled = !write && _Id != 0;
            btn_save.Enabled = write;
        }

        private void Clear()
        {
            txt_name.Clear();
            txt_location.Clear();
            txt_capacity.Value = 0;
            txt_pic.Image = Properties.Resources.addImage;
            txt_price.Clear();
            txt_type.SelectedIndex = -1;
        }

        private void Management_Load(object sender, EventArgs e)
        {
            loadData();
            setMode(false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _Mode = "add";
            setMode(true);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_Id == 0) return;
            _Mode = "edit";
            setMode(true);
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (_Id == 0) return;
            var dr = MessageBox.Show("Apakah Anda yakin ingin menghapus data ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                var space = _Context.Spaces.FirstOrDefault(s => s.SpaceId == _Id);
                if (space != null)
                {
                    _Context.Spaces.Remove(space);
                    _Context.SaveChanges();
                    MessageBox.Show("Data berhasil dihapus");
                    loadData();
                    Clear();
                    _Id = 0;
                }
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            setMode(false);
            _Id = 0;
            Clear();
            _Mode = "";
        }

        private void txt_price_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txt_name.Text) || String.IsNullOrEmpty(txt_location.Text) || txt_capacity.Value == 0 || txt_type.SelectedIndex == -1 || String.IsNullOrEmpty(txt_price.Text))
            {
                MessageBox.Show("Semua field wajib diisi");
                return;
            }

            try
            {
                if (_Mode == "add")
                {
                    var exit = _Context.Spaces.FirstOrDefault(s => s.Name == txt_name.Text);
                    if (exit != null)
                    {
                        MessageBox.Show("Nama space sudah ada silahkan ganti nama space lain");
                        return;
                    }

                    if (exit == null)
                    {
                        var space = new Space
                        {
                            Name = txt_name.Text,
                            Location = txt_location.Text,
                            Capacity = (int)txt_capacity.Value,
                            Type = txt_type.SelectedItem.ToString(),
                            Price = decimal.Parse(txt_price.Text),
                            Foto = imageArray(txt_pic.Image)
                        };
                        _Context.Spaces.Add(space);
                    }
                }

                else if (_Mode == "edit")
                {
                    var space = _Context.Spaces.Find(_Id);
                    if (space != null)
                    {
                        space.Name = txt_name.Text;
                        space.Location = txt_location.Text;
                        space.Capacity = (int)txt_capacity.Value;
                        space.Type = txt_type.SelectedItem.ToString();
                        space.Price = decimal.Parse(txt_price.Text);
                        space.Foto = imageArray(txt_pic.Image);
                    }
                }

                _Context.SaveChanges();
                MessageBox.Show("Data berhasil disimpan");

                _Mode = "";
                loadData();
                Clear();
                setMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }


        }

        private void txt_pic_Click(object sender, EventArgs e)
        {
            if (_Mode == "edit" || _Mode == "add")
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txt_pic.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            loadData(txt_search.Text);
            setMode(false);
        }

        private void dg_space_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dg_space_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_space.Rows[e.RowIndex];
                _Id = int.Parse(row.Cells["SpaceId"].Value.ToString());

                var space = _Context.Spaces.FirstOrDefault(s => s.SpaceId == _Id);
                if (space != null)
                {
                    txt_name.Text = space.Name;
                    txt_location.Text = space.Location;
                    txt_capacity.Value = space.Capacity;
                    txt_price.Text = space.Price.HasValue ? space.Price.Value.ToString() : "";
                    if (space.Foto != null && space.Foto.Length > 0)
                    {
                        using (var ms = new System.IO.MemoryStream(space.Foto))
                        {
                            txt_pic.Image = Image.FromStream(ms);
                        }
                    }

                    else
                    {
                        txt_pic.Image = Properties.Resources.addImage;
                    }
                }

                setMode(false);
            }
        }

        private byte[] imageArray(Image img)
        {
            if (img == null) return null;

            try
            {
                using (Bitmap bmp = new Bitmap(img))
                using (var ms = new System.IO.MemoryStream())
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengonversi gambar: " + ex.Message);
                return null;
            }
        }

        private void btn_management_Click(object sender, EventArgs e)
        {
            if (_Id == null)
            {
                MessageBox.Show("Pilih space terlebih dahulu");
                return;
            }

            if (_Id != null)
            {
                Room_Management rm = new Room_Management(_Id);
                rm.ShowDialog();
            }
        }
    }
}
