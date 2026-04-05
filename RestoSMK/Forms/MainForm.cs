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
    public partial class MainForm : Form
    {
        private DataConnection _Context;
        private User _user;
        public MainForm(User user)
        {
            InitializeComponent();
            _Context = new DataConnection();
            _user = user;
        }

        private void Content(UserControl content)
        {
            if (panel1.Controls.Count > 0)
            {
                panel1.Controls[0].Dispose();
                panel1.Controls.Clear();
            }

            content.Dock = DockStyle.Fill;  
            panel1.Controls.Add(content);
        }


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if(_user != null)
            {
                switch (_user.Status.ToLower())
                {
                    case "admin":
                        Content(new AdminC(_user));
                        break;

                    case "kasir":
                        Content(new KasirC(_user));
                        break;

                    case "client":
                        Content(new ClienrtC(_user));
                        break;
                }
            }
        }
    }
}
