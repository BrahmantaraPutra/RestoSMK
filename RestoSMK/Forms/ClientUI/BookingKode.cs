using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoSMK.Forms.ClientUI
{
    public partial class BookingKode : Form
    {
        public BookingKode(string kode)
        {
            InitializeComponent();
            txt_kode.Text = kode;
        }

        private void txt_kode_Click(object sender, EventArgs e) { }

        private void BookingKode_Load(object sender, EventArgs e)
        {

        }
    }
}