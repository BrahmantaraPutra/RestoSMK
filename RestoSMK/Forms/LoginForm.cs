using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.IdentityModel.Tokens;
using RestoSMK.Data;
using RestoSMK.Models;

namespace RestoSMK.Forms
{
    public partial class LoginForm : Form
    {
        private DataConnection _Context;
        public LoginForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String email = textBox1.Text;
            String password = textBox2.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(password))
            {
                MessageBox.Show("Email dan Password wajib di isi");
                return;
            }

            var valid = _Context.Users.FirstOrDefault(x => x.Email == email && x.Password == password);

            if (valid != null)
            {
                MessageBox.Show("Selamat datang di RestoSMK " + valid.Nama);
                MainForm form = new MainForm(valid);
                form.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Password anda salah");
                return;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm form = new RegisterForm();
            form.Show();
            this.Hide();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
