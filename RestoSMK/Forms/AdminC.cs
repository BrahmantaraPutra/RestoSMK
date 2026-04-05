using Accessibility;
using RestoSMK.Data;
using RestoSMK.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestoSMK.Data;
using RestoSMK.Models;
using RestoSMK.Forms.AdminUI;

namespace RestoSMK.Forms
{
    public partial class AdminC : UserControl
    {
        private DataConnection _Context;
        private User _user;
        public AdminC(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
            label2.Text = _user.Nama;
            label3.Text = _user.Status;
        }

        private void setActive(Button aktif)
        {
            button1.BackColor = Color.White;
            button2.BackColor = Color.White;
            button3.BackColor = Color.White;
            button4.BackColor = Color.White;

            aktif.BackColor = Color.AliceBlue;
        }

        private void Navigasi(UserControl navigasi)
        {
            if (panel_content.Controls.Count > 0)
            {
                panel_content.Controls[0].Dispose();
                panel_content.Controls.Clear();
            }

            navigasi.Dock = DockStyle.Fill;
            panel_content.Controls.Add(navigasi);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            setActive(button1);
            Navigasi(new MejaC());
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

        private void panel_content_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            setActive(button2);
            Navigasi(new MenuC());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            setActive(button3);
            Navigasi(new PenggunaC());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            setActive(button4);
            Navigasi(new ReportC());
        }
    }
}
