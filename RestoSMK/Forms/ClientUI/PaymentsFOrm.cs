using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using RestoSMK.Data;
using RestoSMK.Models;
using static RestoSMK.Forms.ClienrtC;

namespace RestoSMK.Forms.ClientUI
{
    public partial class PaymentsFOrm : Form
    {
        private DataConnection _Context;
        private int _mejaId;
        private int _userId;
        private List<CartMenu> _items;
        private decimal _total;

        public PaymentsFOrm(int mejaId, int userId, List<CartMenu> items)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _mejaId = mejaId;
            _userId = userId;
            _items = items;
            _total = _items.Sum(x => x.qty * x.Harga);
            txt_total.Text = _total.ToString("N0");
        }

        private void btn_pay_Click(object sender, EventArgs e)
        {
            try
            {
                // Validasi input minimal
                if (string.IsNullOrEmpty(txt_metode.Text))
                {
                    MessageBox.Show("Pilih metode pembayaran terlebih dahulu");
                    return;
                }

                string kodeBooking = "BK-" + DateTime.Now.ToString("yyyyMMdd") + "-" + new Random().Next(100, 999);

                // Perbaikan Parse DP: Hilangkan titik ribuan agar tidak error
                decimal dp = 0;
                string dpRaw = txt_dp.Text.Replace(".", "").Replace(",", "");
                if (!string.IsNullOrEmpty(dpRaw))
                {
                    dp = decimal.Parse(dpRaw);
                }

                var trx = new Transaksi
                {
                    UserId = _userId,
                    MejaId = _mejaId,
                    KodeBooking = kodeBooking,
                    TglJamTrx = DateTime.Now,
                    StatusTransaksi = "pending",
                    NominalDp = dp,
                    MetodePembayaranDp = txt_metode.Text,
                    StatusPembayaranDp = "pending",
                    TotalBayar = _total,
                    Kekurangan = _total - dp,
                    MetodePembayaranTrx = "pending",
                    CreatedAt = DateTime.Now // Tambahkan jika kolom ini NOT NULL di DB
                };

                _Context.Transaksis.Add(trx);
                _Context.SaveChanges(); // Simpan header dulu

                foreach (var item in _items)
                {
                    var detail = new DetailTransaksi
                    {
                        TransaksiId = trx.TransaksiId,
                        MenuId = item.MenuId,
                        Qty = item.qty,
                        Harga = item.Harga
                    };
                    _Context.DetailTransaksis.Add(detail);
                }

                _Context.SaveChanges(); // Simpan detail

                BookingKode formKode = new BookingKode(kodeBooking);
                formKode.ShowDialog(); // Gunakan ShowDialog agar form payment tidak tertutup duluan
                this.Close();
            }
            catch (Exception ex)
            {
                // TAMPILKAN INNER EXCEPTION (Ini kunci agar tahu error DB-nya apa)
                string errorMsg = ex.Message;
                if (ex.InnerException != null) errorMsg += "\nDetail: " + ex.InnerException.Message;
                MessageBox.Show(errorMsg);
            }
        }

        private void PaymentsFOrm_Load(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void txt_total_TextChanged(object sender, EventArgs e) { }
        private void txt_dp_TextChanged(object sender, EventArgs e) { }
        private void txt_metode_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}