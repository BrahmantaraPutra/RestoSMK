namespace RestoSMK.Forms.AdminUI
{
    partial class MejaC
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            dg_meja = new DataGridView();
            groupBox2 = new GroupBox();
            txt_no = new NumericUpDown();
            txt_kapa = new NumericUpDown();
            txt_status = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btn_add = new Button();
            btn_edit = new Button();
            btn_del = new Button();
            btn_save = new Button();
            btn_cancel = new Button();
            btn_import = new Button();
            label5 = new Label();
            txt_seacrh = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dg_meja).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)txt_no).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txt_kapa).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(19, 12);
            label1.Name = "label1";
            label1.Size = new Size(178, 21);
            label1.TabIndex = 0;
            label1.Text = "Manamegement Meja";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dg_meja);
            groupBox1.Location = new Point(19, 47);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(928, 463);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // dg_meja
            // 
            dg_meja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dg_meja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dg_meja.Dock = DockStyle.Fill;
            dg_meja.Location = new Point(3, 19);
            dg_meja.Name = "dg_meja";
            dg_meja.Size = new Size(922, 441);
            dg_meja.TabIndex = 0;
            dg_meja.CellClick += dg_meja_CellClick;
            dg_meja.CellContentClick += dg_meja_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txt_no);
            groupBox2.Controls.Add(txt_kapa);
            groupBox2.Controls.Add(txt_status);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Location = new Point(19, 527);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(278, 183);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Kelola Meja";
            // 
            // txt_no
            // 
            txt_no.Enabled = false;
            txt_no.Location = new Point(15, 48);
            txt_no.Name = "txt_no";
            txt_no.Size = new Size(246, 23);
            txt_no.TabIndex = 7;
            txt_no.TextAlign = HorizontalAlignment.Center;
            // 
            // txt_kapa
            // 
            txt_kapa.Enabled = false;
            txt_kapa.Location = new Point(15, 93);
            txt_kapa.Name = "txt_kapa";
            txt_kapa.Size = new Size(246, 23);
            txt_kapa.TabIndex = 6;
            txt_kapa.TextAlign = HorizontalAlignment.Center;
            // 
            // txt_status
            // 
            txt_status.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_status.Enabled = false;
            txt_status.FormattingEnabled = true;
            txt_status.Items.AddRange(new object[] { "dipesan", "kosong", "terisi" });
            txt_status.Location = new Point(15, 136);
            txt_status.Name = "txt_status";
            txt_status.Size = new Size(246, 23);
            txt_status.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 118);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 2;
            label4.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 74);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 1;
            label3.Text = "Kapasitas";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 30);
            label2.Name = "label2";
            label2.Size = new Size(52, 15);
            label2.TabIndex = 0;
            label2.Text = "No Meja";
            // 
            // btn_add
            // 
            btn_add.Location = new Point(303, 540);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(100, 32);
            btn_add.TabIndex = 3;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // btn_edit
            // 
            btn_edit.Location = new Point(303, 575);
            btn_edit.Name = "btn_edit";
            btn_edit.Size = new Size(100, 32);
            btn_edit.TabIndex = 4;
            btn_edit.Text = "Edit";
            btn_edit.UseVisualStyleBackColor = true;
            btn_edit.Click += btn_edit_Click;
            // 
            // btn_del
            // 
            btn_del.Location = new Point(303, 613);
            btn_del.Name = "btn_del";
            btn_del.Size = new Size(100, 32);
            btn_del.TabIndex = 5;
            btn_del.Text = "Delete";
            btn_del.UseVisualStyleBackColor = true;
            btn_del.Click += btn_del_Click;
            // 
            // btn_save
            // 
            btn_save.Location = new Point(303, 651);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(100, 32);
            btn_save.TabIndex = 6;
            btn_save.Text = "Save";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Click += btn_save_Click;
            // 
            // btn_cancel
            // 
            btn_cancel.Location = new Point(303, 689);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(100, 32);
            btn_cancel.TabIndex = 7;
            btn_cancel.Text = "Cancel";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += button5_Click;
            // 
            // btn_import
            // 
            btn_import.Location = new Point(844, 540);
            btn_import.Name = "btn_import";
            btn_import.Size = new Size(100, 32);
            btn_import.TabIndex = 8;
            btn_import.Text = "Import";
            btn_import.UseVisualStyleBackColor = true;
            btn_import.Click += btn_import_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(668, 29);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 6;
            label5.Text = "Search";
            // 
            // txt_seacrh
            // 
            txt_seacrh.Location = new Point(716, 26);
            txt_seacrh.Name = "txt_seacrh";
            txt_seacrh.Size = new Size(231, 23);
            txt_seacrh.TabIndex = 9;
            txt_seacrh.TextChanged += txt_seacrh_TextChanged;
            // 
            // MejaC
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
            Name = "MejaC";
            Size = new Size(984, 761);
            Load += MejaC_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dg_meja).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)txt_no).EndInit();
            ((System.ComponentModel.ISupportInitialize)txt_kapa).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private DataGridView dg_meja;
        private GroupBox groupBox2;
        private Label label3;
        private Label label2;
        private ComboBox txt_status;
        private Label label4;
        private Button btn_add;
        private Button btn_edit;
        private Button btn_del;
        private Button btn_save;
        private Button btn_cancel;
        private Button btn_import;
        private Label label5;
        private TextBox txt_seacrh;
        private NumericUpDown txt_kapa;
        private NumericUpDown txt_no;
    }
}
