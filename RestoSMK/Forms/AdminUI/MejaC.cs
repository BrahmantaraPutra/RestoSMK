using RestoSMK.Data;
using RestoSMK.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;

namespace RestoSMK.Forms.AdminUI
{
    public partial class MejaC : UserControl
    {
        private DataConnection _Context;
        private String _mode = "";
        private int _select = 0;
        public MejaC()
        {
            InitializeComponent();
            _Context = new DataConnection();
            LoadData();
            setMode(false);
        }

        private void LoadData(String seacrh = "")
        {
            var query = _Context.Mejas.AsQueryable();

            if (!String.IsNullOrEmpty(seacrh))
            {
                query = query.Where(m => m.NoMeja.ToString().Contains(seacrh) || m.Status.Contains(seacrh));
            }

            dg_meja.DataSource = query.Select(m => new
            {
                m.MejaId,
                m.NoMeja,
                m.Kapasitas,
                m.Status
            }).ToList();

            if (dg_meja.Columns[0] != null)
            {
                dg_meja.Columns[0].Visible = false;
            }

        }

        private void setMode(bool write)
        {
            txt_no.Enabled = write;
            txt_status.Enabled = write;
            txt_kapa.Enabled = write;

            btn_add.Enabled = !write;
            btn_edit.Enabled = !write && _select != 0;
            btn_del.Enabled = !write && _select != 0;
            btn_save.Enabled = write;
            btn_cancel.Enabled = write;
        }

        private void Clear()
        {
            txt_no.Value = 0;
            txt_status.SelectedIndex = -1;
            txt_kapa.Value = 0;
        }


        private void button5_Click(object sender, EventArgs e)
        {
            setMode(false);
            _select = 0;
            Clear();
            _mode = "";
        }

        private void MejaC_Load(object sender, EventArgs e)
        {
            LoadData();
            setMode(false);
        }

        private void txt_seacrh_TextChanged(object sender, EventArgs e)
        {
            LoadData(txt_seacrh.Text);
            setMode(false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            setMode(true);
            _mode = "add";
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            if (_select == 0) return;
            setMode(true);
            _mode = "edit";
        }

        private void btn_del_Click(object sender, EventArgs e)
        {
            if (_select == 0) return;
            {
                DialogResult dr = MessageBox.Show("Konfirmasi", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


                if (dr == DialogResult.Yes)
                {
                    var mejas = _Context.Mejas.Find(_select);
                    if (mejas != null)
                    {
                        _Context.Mejas.Remove(mejas);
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
            if (String.IsNullOrWhiteSpace(txt_no.Text) || txt_kapa.Value == 0 || txt_status.SelectedIndex == -1)
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            try
            {
                if (_mode == "add")
                {
                    var exit = _Context.Mejas.FirstOrDefault(m => m.NoMeja == (int)txt_no.Value);

                    if (exit != null)
                    {
                        MessageBox.Show("No meja sudah terdaftar");
                        return;

                    }

                    if (exit == null)
                    {
                        var query = new Meja
                        {
                            NoMeja = (int)txt_no.Value,
                            Kapasitas = (int)txt_kapa.Value,
                            Status = txt_status.Text
                        };

                        _Context.Mejas.Add(query);
                    }



                }

                else if (_mode == "edit")
                {
                    var meja = _Context.Mejas.Find(_select);

                    if (meja != null)
                    {
                        meja.NoMeja = (int)txt_no.Value;
                        meja.Kapasitas = (int)txt_kapa.Value;
                        meja.Status = txt_status.SelectedIndex.ToString();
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

        private void dg_meja_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dg_meja.Rows[e.RowIndex];
                _select = int.Parse(row.Cells[0].Value.ToString());

                var meja = _Context.Mejas.FirstOrDefault(m => m.MejaId == _select);

                if (meja != null)
                {
                    txt_no.Text = meja.NoMeja.ToString();
                    txt_kapa.Value = decimal.Parse(row.Cells["kapasitas"].Value.ToString());
                    txt_status.SelectedItem = meja.Status.ToString();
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

                            var newMeja = new Meja
                            {
                                NoMeja = row.Cell(1).GetValue<int>(),
                                Kapasitas = row.Cell(2).GetValue<int>(),
                                Status = row.Cell(3).GetValue<String>()
                            };

                            _Context.Mejas.Add(newMeja);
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

        private void dg_meja_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
