namespace RestoSMK.Forms.AdminUI
{
    partial class MenuC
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
            txt_seacrh = new TextBox();
            label5 = new Label();
            btn_import = new Button();
            btn_cancel = new Button();
            btn_save = new Button();
            btn_del = new Button();
            btn_edit = new Button();
            btn_add = new Button();
            groupBox2 = new GroupBox();
            txt_nama = new TextBox();
            txt_harga = new TextBox();
            txt_stoj = new NumericUpDown();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            dg_menu = new DataGridView();
            label1 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_stoj).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_menu).BeginInit();
            SuspendLayout();
            // 
            // txt_seacrh
            // 
            txt_seacrh.Location = new Point(714, 27);
            txt_seacrh.Name = "txt_seacrh";
            txt_seacrh.Size = new Size(231, 23);
            txt_seacrh.TabIndex = 20;
            txt_seacrh.TextChanged += txt_seacrh_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(666, 30);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 16;
            label5.Text = "Search";
            // 
            // btn_import
            // 
            btn_import.Location = new Point(842, 541);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(100, 32);
            btn_import.TabIndex = 19;
            btn_import.Text = "Import";
            btn_import.UseVisualStyleBackColor = true;
            btn_import.Click += btn_import_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(301, 690);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(100, 32);
            btn_cancel.TabIndex = 18;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(301, 652);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(100, 32);
            btn_save.TabIndex = 17;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_del
            // 
            btn_del.Location = new Point(301, 614);
            btn_del.Name = "btn_del";
            btn_del.Size = new Size(100, 32);
            btn_del.TabIndex = 15;
            btn_del.Text = "Delete";
            btn_del.UseVisualStyleBackColor = true;
            btn_del.Click += btn_del_Click;
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(301, 576);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(100, 32);
            btn_edit.TabIndex = 14;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_add
            // 
            btn_add.Location = new Point(301, 541);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(100, 32);
            btn_add.TabIndex = 13;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_nama);
            groupBox2.Controls.Add(txt_harga);
            groupBox2.Controls.Add(txt_stoj);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(17, 528);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 183);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Kelola Meja";
            // 
            // txt_nama
            // 
            txt_nama.Location = new Point(15, 48);
            txt_nama.Name = "txt_nama";
            txt_nama.Size = new Size(246, 23);
            txt_nama.TabIndex = 10;
            txt_nama.KeyPress += txt_nama_KeyPress;
            // 
            // txt_harga
            // 
            txt_harga.Location = new Point(15, 92);
            txt_harga.Name = "txt_harga";
            txt_harga.Size = new Size(246, 23);
            txt_harga.TabIndex = 9;
            txt_harga.KeyPress += txt_harga_KeyPress;
            // 
            // txt_stoj
            // 
            txt_stoj.Enabled = false;
            txt_stoj.Location = new Point(15, 136);
            txt_stoj.Name = "txt_stoj";
            txt_stoj.Size = new Size(246, 23);
            txt_stoj.TabIndex = 8;
            txt_stoj.TextAlign = HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 118);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 2;
            label4.Text = "Stok";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 74);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 1;
            label3.Text = "Harga";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 30);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 0;
            label2.Text = "Nama Menu";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dg_menu);
            groupBox1.Location = new Point(17, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(928, 463);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            // 
            // dg_menu
            // 
            dg_menu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_menu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_menu.Dock = DockStyle.Fill;
            dg_menu.Location = new Point(3, 19);
            dg_menu.Name = "dg_menu";
            dg_menu.Size = new Size(922, 441);
            dg_menu.TabIndex = 0;
            dg_menu.CellClick += dg_menu_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 13);
            label1.Name = "label1";
            label1.Size = new Size(184, 21);
            label1.TabIndex = 10;
            label1.Text = "Manamegement Menu";
            // 
            // MenuC
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txt_seacrh);
            Controls.Add(label5);
            Controls.Add(btn_import);
            Controls.Add(btn_cancel);
            Controls.Add(btn_save);
            Controls.Add(btn_del);
            Controls.Add(btn_edit);
            Controls.Add(btn_add);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Name = "MenuC";
            Size = new Size(984, 761);
            Load += MenuC_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_stoj).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dg_menu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_seacrh;
        private Label label5;
        private Button btn_import;
        private Button btn_cancel;
        private Button btn_save;
        private Button btn_del;
        private Button btn_edit;
        private Button btn_add;
        private GroupBox groupBox2;
        private Label label4;
        private Label label3;
        private Label label2;
        private GroupBox groupBox1;
        private DataGridView dg_menu;
        private Label label1;
        private TextBox txt_nama;
        private TextBox txt_harga;
        private NumericUpDown txt_stoj;
    }
}
