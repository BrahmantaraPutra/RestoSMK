using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestoSMK.Data;
using RestoSMK.Models;
using ClosedXML.Excel;
using System.IO;
using DocumentFormat.OpenXml.Wordprocessing;

namespace RestoSMK.Forms.AdminUI
{
    public partial class MenuC : UserControl
    {

        private DataConnection _Context;
        private String _mode = "";
        private int _select = 0;
        public MenuC()
        {
            _Context = new DataConnection();
            InitializeComponent();
            LoadData();
            setMode(false);
        }

        private void LoadData(String seacrh = "")
        {
            var query = _Context.Menus.AsQueryable();

            if (!String.IsNullOrEmpty(seacrh))
            {
                query = query.Where(m => m.NamaMenu.Contains(seacrh));
            }

            dg_menu.DataSource = query.Select(m => new
            {
                m.MenuId,
                m.NamaMenu,
                m.Harga,
                m.Stok
            }).ToList();

            if (dg_menu.Columns[0] != null)
            {
                dg_menu.Columns[0].Visible = false;
            }

        }

        private void setMode(bool write)
        {
            txt_nama.ReadOnly = !write;
            txt_harga.ReadOnly = !write;
            txt_stoj.Enabled = write;

            btn_add.Enabled = !write;
            btn_edit.Enabled = !write && _select != 0;
            btn_del.Enabled = !write && _select != 0;
            btn_save.Enabled = write;
            btn_cancel.Enabled = write;
        }

        private void Clear()
        {
            txt_stoj.Value = 0;
            txt_nama.Clear();
            txt_harga.Clear();
        }



        private void txt_nama_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void MenuC_Load(object sender, EventArgs e)
        {

        }

        private void dg_menu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_menu.Rows[e.RowIndex];
                _select = int.Parse(row.Cells[0].Value.ToString());

                var meja = _Context.Menus.FirstOrDefault(m => m.MenuId == _select);

                if (meja != null)
                {
                    txt_nama.Text = meja.NamaMenu.ToString();
                    txt_harga.Text = meja.Harga.ToString();
                    txt_stoj.Value = int.Parse(row.Cells["Stok"].Value.ToString());
                }
            }

            setMode(false);
        }

        private void btn_import_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Files|*.xlsx;*.xlm;*xlsb";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook(ofd.FileName))
                    {
                        var workshet = workbook.Worksheet(1);
                        var rows = workshet.RangeUsed().RowsUsed();

                        foreach (var row in rows)
                        {
                            if (row.RowNumber() == 1) continue;

                            var newMeja = new Menu
                            {
                                NamaMenu = row.Cell(3).GetValue<String>(),
                                Stok = row.Cell(1).GetValue<int>(),
                                Harga = row.Cell(2).GetValue<int>()

                            };

                            _Context.Menus.Add(newMeja);
                        }

                        _Context.SaveChanges();
                        MessageBox.Show("import berhasil");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _mode = "add";
            setMode(true);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_select == 0) return;
            _mode = "edit";
            setMode(true);

        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (_select == 0) return;
            {
                DialogResult dr = MessageBox.Show("Konfirmasi", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


                if (dr == DialogResult.Yes)
                {
                    var Menu = _Context.Menus.Find(_select);
                    if (Menu != null)
                    {
                        _Context.Menus.Remove(Menu);
                        _Context.SaveChanges();
                        LoadData();
                        Clear();
                        setMode(false);
                        _select = 0;
                    }
                }
            }

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txt_nama.Text) || txt_stoj.Value == 0 || String.IsNullOrWhiteSpace(txt_nama.Text))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            try
            {
                if (_mode == "add")
                {
                    var exit = _Context.Menus.FirstOrDefault(m => m.NamaMenu == txt_nama.Text);

                    if (exit != null)
                    {
                        MessageBox.Show("Menu sudah terdaftar");
                        return;

                    }

                    if (exit == null)
                    {
                        var query = new Menu
                        {
                            NamaMenu = txt_nama.Text,
                            Harga = decimal.Parse(txt_harga.Text),
                            Stok = (int)txt_stoj.Value
                        };

                        _Context.Menus.Add(query);
                    }



                }

                else if (_mode == "edit")
                {
                    var meja = _Context.Menus.Find(_select);

                    if (meja != null)
                    {
                        meja.NamaMenu = txt_nama.Text;
                        meja.Harga = decimal.Parse(txt_harga.Text);
                        meja.Stok = (int)txt_stoj.Value;
                    }
                }

                _Context.SaveChanges();
                LoadData();
                Clear();
                setMode(false);
                _mode = "";
                _select = 0;
                MessageBox.Show("data berhasil di simpan");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            setMode(false);
            _select = 0;
            Clear();
            _mode = "";
        }

        private void txt_seacrh_TextChanged(object sender, EventArgs e)
        {
            LoadData(txt_seacrh.Text);
            setMode(false);
        }

        private void txt_harga_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
