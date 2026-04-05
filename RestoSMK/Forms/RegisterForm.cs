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

namespace RestoSMK.Forms
{
    public partial class RegisterForm : Form
    {
        private DataConnection _Context;
        public RegisterForm()
        {
            InitializeComponent();
            _Context = new DataConnection();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm form = new LoginForm();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String email = textBox1.Text;
            String password = textBox2.Text;
            String nama = textBox3.Text;
            String no = textBox4.Text;
            String alam = textBox5.Text;

            if (String.IsNullOrEmpty(email) || String.IsNullOrEmpty(password) || String.IsNullOrEmpty(nama) || String.IsNullOrEmpty(no) || String.IsNullOrEmpty(alam))
            {
                MessageBox.Show("Semua field wajib di isi");
                return;
            }

            var exit = _Context.Users.FirstOrDefault(u => u.Email == email);

            if (exit != null)
            {
                MessageBox.Show("Email sudah terdaftar");
                return;
            }

            if (exit == null)
            {
                try
                {
                    var newUser = new User
                    {
                        Email = email,
                        Password = password,
                        Nama = nama,
                        NoHp = no.ToString(),
                        Alamat = alam
                    };
                    _Context.Users.Add(newUser);
                    _Context.SaveChanges();

                    MessageBox.Show("Selamat datang di RestoSMK");
                    MainForm form = new MainForm(newUser);
                    form.Show();
                    this.Hide();

                }catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        }
    }
