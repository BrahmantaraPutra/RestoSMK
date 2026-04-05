namespace RestoSMK.Forms.ClientUI
{
    partial class BookingKode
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txt_kode = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 23);
            label1.Name = "label1";
            label1.Size = new Size(155, 15);
            label1.TabIndex = 0;
            label1.Text = "Simpan Kode Booking Anda";
            // 
            // txt_kode
            // 
            txt_kode.AutoSize = true;
            txt_kode.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txt_kode.Location = new Point(56, 50);
            txt_kode.Name = "txt_kode";
            txt_kode.Size = new Size(291, 30);
            txt_kode.TabIndex = 1;
            txt_kode.Text = "Simpan Kode Booking Anda";
            txt_kode.TextAlign = ContentAlignment.MiddleCenter;
            txt_kode.Click += txt_kode_Click;
            // 
            // BookingKode
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 139);
            Controls.Add(txt_kode);
            Controls.Add(label1);
            Name = "BookingKode";
            StartPosition = FormStartPosition.CenterScreen;
            Load += BookingKode_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label txt_kode;
    }
}