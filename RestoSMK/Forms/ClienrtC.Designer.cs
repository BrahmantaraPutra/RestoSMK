namespace RestoSMK.Forms
{
    partial class ClienrtC
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button5 = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label4 = new Label();
            txt_jumlahmenu = new NumericUpDown();
            label6 = new Label();
            del_menu = new Button();
            add_menu = new Button();
            groupBox4 = new GroupBox();
            dg_fixmenu = new DataGridView();
            txt_date = new DateTimePicker();
            groupBox3 = new GroupBox();
            dg_meja = new DataGridView();
            txt_seacrh = new TextBox();
            label5 = new Label();
            btn_confirm = new Button();
            groupBox2 = new GroupBox();
            txt_no = new NumericUpDown();
            label7 = new Label();
            groupBox1 = new GroupBox();
            dg_menu = new DataGridView();
            label8 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlahmenu).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_fixmenu).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_meja).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_no).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_menu).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(button5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 761);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // button5
            // 
            button5.Location = new Point(13, 587);
            button5.Name = "button5";
            button5.Size = new Size(171, 34);
            button5.TabIndex = 7;
            button5.Text = "Logout";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 54);
            label3.Name = "label3";
            label3.Size = new Size(30, 15);
            label3.TabIndex = 2;
            label3.Text = "Role";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(13, 25);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 10);
            label1.Name = "label1";
            label1.Size = new Size(130, 15);
            label1.TabIndex = 0;
            label1.Text = "Welcome to Resto SMK";
            // 
            // panel2
            // 
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_jumlahmenu);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(del_menu);
            panel2.Controls.Add(add_menu);
            panel2.Controls.Add(groupBox4);
            panel2.Controls.Add(txt_date);
            panel2.Controls.Add(groupBox3);
            panel2.Controls.Add(txt_seacrh);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(btn_confirm);
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(groupBox1);
            panel2.Controls.Add(label8);
            panel2.Location = new Point(200, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(984, 761);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(715, 498);
            label4.Name = "label4";
            label4.Size = new Size(168, 21);
            label4.TabIndex = 41;
            label4.Text = "Konfirmasi Pesanan?";
            // 
            // txt_jumlahmenu
            // 
            txt_jumlahmenu.Enabled = false;
            txt_jumlahmenu.Location = new Point(491, 212);
            txt_jumlahmenu.Name = "txt_jumlahmenu";
            txt_jumlahmenu.Size = new Size(214, 23);
            txt_jumlahmenu.TabIndex = 28;
            txt_jumlahmenu.TextAlign = HorizontalAlignment.Center;
            txt_jumlahmenu.ValueChanged += txt_jumlahmenu_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(433, 214);
            label6.Name = "label6";
            label6.Size = new Size(53, 15);
            label6.TabIndex = 40;
            label6.Text = "Quantity";
            // 
            // del_menu
            // 
            del_menu.Location = new Point(718, 351);
            del_menu.Name = "del_menu";
            del_menu.Size = new Size(100, 32);
            del_menu.TabIndex = 39;
            del_menu.Text = "Delete";
            del_menu.UseVisualStyleBackColor = true;
            del_menu.Click += del_menu_Click;
            // 
            // add_menu
            // 
            add_menu.Location = new Point(605, 241);
            add_menu.Name = "add_menu";
            add_menu.Size = new Size(100, 32);
            add_menu.TabIndex = 38;
            add_menu.Text = "Add";
            add_menu.UseVisualStyleBackColor = true;
            add_menu.Click += add_menu_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dg_fixmenu);
            groupBox4.Location = new Point(715, 64);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(249, 281);
            groupBox4.TabIndex = 37;
            groupBox4.TabStop = false;
            groupBox4.Text = "Menu Reservasi";
            // 
            // dg_fixmenu
            // 
            dg_fixmenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_fixmenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_fixmenu.Dock = DockStyle.Fill;
            dg_fixmenu.Location = new Point(3, 19);
            dg_fixmenu.Name = "dg_fixmenu";
            dg_fixmenu.Size = new Size(243, 259);
            dg_fixmenu.TabIndex = 0;
            dg_fixmenu.CellClick += dg_fixmenu_CellClick;
            dg_fixmenu.CellContentClick += dg_fixmenu_CellContentClick;
            // 
            // txt_date
            // 
            txt_date.Location = new Point(200, 35);
            txt_date.Name = "txt_date";
            txt_date.Size = new Size(200, 23);
            txt_date.TabIndex = 36;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dg_meja);
            groupBox3.Location = new Point(16, 64);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(384, 423);
            groupBox3.TabIndex = 35;
            groupBox3.TabStop = false;
            groupBox3.Text = "Meja Tersedia";
            // 
            // dg_meja
            // 
            dg_meja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_meja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_meja.Dock = DockStyle.Fill;
            dg_meja.Location = new Point(3, 19);
            dg_meja.Name = "dg_meja";
            dg_meja.Size = new Size(378, 401);
            dg_meja.TabIndex = 0;
            dg_meja.CellClick += dg_meja_CellClick;
            dg_meja.CellContentClick += dg_meja_CellContentClick;
            // 
            // txt_seacrh
            // 
            txt_seacrh.Location = new Point(540, 38);
            txt_seacrh.Name = "txt_seacrh";
            txt_seacrh.Size = new Size(165, 23);
            txt_seacrh.TabIndex = 34;
            txt_seacrh.TextChanged += txt_seacrh_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(492, 41);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 32;
            label5.Text = "Search";
            // 
            // btn_confirm
            // 
            btn_confirm.Location = new Point(715, 522);
            btn_confirm.Name = "btn_confirm";
            btn_confirm.Size = new Size(100, 32);
            btn_confirm.TabIndex = 33;
            btn_confirm.Text = "Confirm";
            btn_confirm.UseVisualStyleBackColor = true;
            btn_confirm.Click += btn_confirm_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_no);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(16, 498);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 93);
            groupBox2.TabIndex = 31;
            groupBox2.TabStop = false;
            groupBox2.Text = "Pilih Meja";
            // 
            // txt_no
            // 
            txt_no.Enabled = false;
            txt_no.Location = new Point(15, 48);
            txt_no.Name = "txt_no";
            txt_no.ReadOnly = true;
            txt_no.Size = new Size(246, 23);
            txt_no.TabIndex = 7;
            txt_no.TextAlign = HorizontalAlignment.Center;
            txt_no.ValueChanged += txt_no_ValueChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 30);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 0;
            label7.Text = "No Meja";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dg_menu);
            groupBox1.Location = new Point(430, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(279, 133);
            groupBox1.TabIndex = 30;
            groupBox1.TabStop = false;
            groupBox1.Text = "Menu";
            // 
            // dg_menu
            // 
            dg_menu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_menu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_menu.Dock = DockStyle.Fill;
            dg_menu.Location = new Point(3, 19);
            dg_menu.Name = "dg_menu";
            dg_menu.Size = new Size(273, 111);
            dg_menu.TabIndex = 0;
            dg_menu.CellClick += dg_menu_CellClick;
            dg_menu.CellContentClick += dg_menu_CellContentClick;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(16, 10);
            label8.Name = "label8";
            label8.Size = new Size(117, 21);
            label8.TabIndex = 29;
            label8.Text = "Booking Form";
            // 
            // ClienrtC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ClienrtC";
            Size = new Size(1184, 761);
            Load += ClienrtC_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_jumlahmenu).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dg_fixmenu).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dg_meja).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_no).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dg_menu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button5;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Label label4;
        private NumericUpDown txt_jumlahmenu;
        private Label label6;
        private Button del_menu;
        private Button add_menu;
        private GroupBox groupBox4;
        private DataGridView dg_fixmenu;
        private DateTimePicker txt_date;
        private GroupBox groupBox3;
        private DataGridView dg_meja;
        private TextBox txt_seacrh;
        private Label label5;
        private Button btn_confirm;
        private GroupBox groupBox2;
        private NumericUpDown txt_no;
        private Label label7;
        private GroupBox groupBox1;
        private DataGridView dg_menu;
        private Label label8;
    }
}
