using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using RestoSMK.Data;
using RestoSMK.Models;
using RestoSMK.Forms.ClientUI;

namespace RestoSMK.Forms
{
    public partial class ClienrtC : UserControl
    {
        private DataConnection _Context;
        private User _user;
        private int _selMeja = 0;
        private int _selMenu = 0;
        private int _selfixmenu = 0;
        private BindingList<CartMenu> _cart = new BindingList<CartMenu>();

        public ClienrtC(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
            label2.Text = _user.Nama;
            label3.Text = _user.Status;

            dg_fixmenu.DataSource = _cart;
        }

        public class CartMenu
        {
            public int MenuId { get; set; }
            public string MenuName { get; set; }
            public int qty { get; set; }
            public decimal Harga { get; set; }
        }


        private void AvaiMeja()
        {
            var transaksi = _Context.Transaksis
                .Where(t => t.CreatedAt == txt_date.Value)
                .Select(t => t.MejaId)
                .ToList();

            dg_meja.DataSource = _Context.Mejas
                .Where(m => !transaksi.Contains(m.MejaId))
                .Select(m => new { m.NoMeja, m.Kapasitas })
                .ToList();
        }

        private void LoadMenu(String search = "")
        {
            var query = _Context.Menus.AsQueryable();

            if (!String.IsNullOrEmpty(search))
            {
                query = query.Where(m => m.NamaMenu.Contains(search));
            }

            dg_menu.DataSource = query.Select(m => new
            {
                m.MenuId,
                m.NamaMenu,
                m.Harga
            }).ToList();

            if (dg_menu.Columns[0] != null)
            {
                dg_menu.Columns[0].Visible = false;
            }
        }

        private void ClienrtC_Load(object sender, EventArgs e)
        {
            AvaiMeja();
            LoadMenu();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Konfirmasi untuk logout", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                FindForm().Close();
                LoginForm form = new LoginForm();
                form.Show();
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dg_meja_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dg_menu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dg_meja_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                var row = dg_meja.Rows[e.RowIndex];
                // Ambil NoMeja untuk tampilan
                txt_no.Value = int.Parse(row.Cells["NoMeja"].Value.ToString());

                // CARI MejaId berdasarkan NoMeja yang diklik
                int nomorNya = (int)txt_no.Value;
                var meja = _Context.Mejas.FirstOrDefault(m => m.NoMeja == nomorNya);

                if (meja != null)
                {
                    _selMeja = meja.MejaId; // Sekarang _selMeja berisi ID asli untuk database
                }
            }
        }

        private void dg_fixmenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selfixmenu = e.RowIndex;
            }
        }

        private void txt_no_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txt_seacrh_TextChanged(object sender, EventArgs e)
        {
            LoadMenu(txt_seacrh.Text);
        }

        private void txt_jumlahmenu_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dg_menu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_menu.Rows[e.RowIndex];
                _selMenu = int.Parse(row.Cells[0].Value.ToString());

                var meja = _Context.Menus.FirstOrDefault(m => m.MenuId == _selMenu);

                if (meja != null)
                {
                    txt_jumlahmenu.Enabled = true;
                }
            }
        }

        private void add_menu_Click(object sender, EventArgs e)
        {
            if (dg_menu.CurrentRow == null || txt_jumlahmenu.Value <= 0)
            {
                MessageBox.Show("Mohon klik menu dan isi jumlah menu yang ingin di pesan");
                return;
            }

            var row = dg_menu.CurrentRow;
            int menuId = int.Parse(row.Cells[0].Value.ToString());
            string nama = row.Cells["NamaMenu"].Value.ToString();
            decimal harga = decimal.Parse(row.Cells["Harga"].Value.ToString());
            int qty = (int)txt_jumlahmenu.Value;

            var exit = _cart.FirstOrDefault(c => c.MenuId == menuId);
            if (exit != null)
            {
                exit.qty += qty;
                dg_fixmenu.Refresh();
            }

            else
            {
                _cart.Add(new CartMenu
                {
                    MenuId = menuId,
                    MenuName = nama,
                    qty = qty,
                    Harga = harga
                });
            }

            txt_jumlahmenu.Value = 1;
        }

        private void dg_fixmenu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void del_menu_Click(object sender, EventArgs e)
        {
            if(_selfixmenu >= 0 && _cart.Count > 0)
            {
                _cart.RemoveAt(_selfixmenu);
                _selfixmenu = -1;
            }
        }

        private void btn_confirm_Click(object sender, EventArgs e)
        {
            if (_selMeja == 0 || _cart.Count == 0)
            {
                MessageBox.Show("Meja dan Menu belum lengkap!");
                return;
            }

          
            var finalItems = _cart.ToList();

            
            PaymentsFOrm payment = new PaymentsFOrm(_selMeja, _user.UserId, _cart.ToList());
            payment.ShowDialog();
        }
    }
}
