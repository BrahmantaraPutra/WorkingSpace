using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Org.BouncyCastle.Bcpg.Sig;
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

namespace WorkingSpace.Forms.AdminUI
{
    public partial class Room_Management : Form
    {
        private DataConnection _Context;
        private int _SpaceId;
        private int _RoomId;
        private String _Mode = "";
        public Room_Management(int SpaceId)
        {
            InitializeComponent();
            _SpaceId = SpaceId;
            _Context = new DataConnection();
        }

        private void loadData()
        {
            var rooms = _Context.Rooms.Where(r => r.SpaceId == _SpaceId).Select(r => new
            {
                r.RoomId,
                r.RoomNumber,
            }).ToList();

            dg_room.DataSource = rooms;
        }
        private void setMode(bool write)
        {
            txt_num.ReadOnly = !write;

            btn_add.Enabled = !write;
            btn_cancel.Enabled = write;
            btn_del.Enabled = !write && _RoomId != 0;
            btn_edit.Enabled = !write && _RoomId != 0;
            btn_save.Enabled = write;
        }

        private void Clear()
        {
            txt_num.Clear();
        }


        private void btn_import_Click(object sender, EventArgs e)
        {

        }

        private void Room_Management_Load(object sender, EventArgs e)
        {
            loadData();
            setMode(false);
        }

        private void dg_room_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dg_room_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var selectedRow = dg_room.Rows[e.RowIndex];
                _RoomId = (int)selectedRow.Cells["RoomId"].Value;
                txt_num.Text = selectedRow.Cells["RoomNumber"].Value.ToString();
                setMode(false);
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _Mode = "add";
            setMode(true);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_RoomId == 0) return;
            _Mode = "edit";
            setMode(true);
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (_RoomId == 0) return;
            var dr = MessageBox.Show("Apakah Anda yakin ingin menghapus Room ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if ( dr == DialogResult.Yes)
            {
                var room = _Context.Rooms.Find(_RoomId);
                if (room != null)
                {
                    _Context.Rooms.Remove(room);
                    _Context.SaveChanges();
                    MessageBox.Show("Room berhasil dihapus.");
                    loadData();
                    Clear();
                    _RoomId = 0;
                }
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            _Mode = "";
            setMode(false);
            Clear();
            _RoomId = 0;

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txt_num.Text))
            {
                MessageBox.Show("Room Number tidak boleh kosong.");
                return;
            }

            try
            {
                if (_Mode == "add")
                {
                    var exit = _Context.Rooms.FirstOrDefault(s => s.RoomNumber == txt_num.Text && s.SpaceId == _SpaceId);
                    if (exit != null)
                    {
                        MessageBox.Show("Nomer ruangaan sudah ada silahkan ganti nomer lain");
                        return;
                    }

                    if (exit == null)
                    {
                        var room = new Room
                        {
                            RoomNumber = txt_num.Text,
                            SpaceId = _SpaceId
                        };
                        _Context.Rooms.Add(room);
                    }
                }

                else if (_Mode == "edit")
                {
                    var room = _Context.Rooms.Find(_RoomId);
                    if (room != null)
                    {
                        room.RoomNumber = txt_num.Text;
                    }
                }

                _Context.SaveChanges();
                MessageBox.Show("Data berhasil disimpan.");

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
    }
}
