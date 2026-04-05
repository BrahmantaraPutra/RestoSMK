namespace RestoSMK.Forms.ClientUI
{
    partial class PaymentsFOrm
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
            label8 = new Label();
            label1 = new Label();
            txt_total = new TextBox();
            txt_dp = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txt_metode = new ComboBox();
            btn_pay = new Button();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(113, 9);
            label8.Name = "label8";
            label8.Size = new Size(104, 21);
            label8.TabIndex = 30;
            label8.Text = "Payment DP";
            label8.Click += label8_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 48);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 31;
            label1.Text = "Total";
            // 
            // txt_total
            // 
            txt_total.Location = new Point(72, 45);
            txt_total.Name = "txt_total";
            txt_total.ReadOnly = true;
            txt_total.Size = new Size(246, 23);
            txt_total.TabIndex = 32;
            txt_total.TextChanged += txt_total_TextChanged;
            // 
            // txt_dp
            // 
            txt_dp.Location = new Point(72, 74);
            txt_dp.Name = "txt_dp";
            txt_dp.Size = new Size(246, 23);
            txt_dp.TabIndex = 34;
            txt_dp.TextChanged += txt_dp_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 77);
            label2.Name = "label2";
            label2.Size = new Size(54, 15);
            label2.TabIndex = 33;
            label2.Text = "Bayar DP";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 109);
            label3.Name = "label3";
            label3.Size = new Size(117, 15);
            label3.TabIndex = 35;
            label3.Text = "Metode Pembayaran";
            // 
            // txt_metode
            // 
            txt_metode.DropDownStyle = ComboBoxStyle.DropDownList;
            txt_metode.FormattingEnabled = true;
            txt_metode.Items.AddRange(new object[] { "Cash", "Transfer Bank", "Qris" });
            txt_metode.Location = new Point(135, 106);
            txt_metode.Name = "txt_metode";
            txt_metode.Size = new Size(183, 23);
            txt_metode.TabIndex = 36;
            txt_metode.SelectedIndexChanged += txt_metode_SelectedIndexChanged;
            // 
            // btn_pay
            // 
            btn_pay.Location = new Point(12, 148);
            btn_pay.Name = "btn_pay";
            btn_pay.Size = new Size(306, 33);
            btn_pay.TabIndex = 37;
            btn_pay.Text = "Pay";
            btn_pay.UseVisualStyleBackColor = true;
            btn_pay.Click += btn_pay_Click;
            // 
            // PaymentsFOrm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 204);
            Controls.Add(btn_pay);
            Controls.Add(txt_metode);
            Controls.Add(label3);
            Controls.Add(txt_dp);
            Controls.Add(label2);
            Controls.Add(txt_total);
            Controls.Add(label1);
            Controls.Add(label8);
            Name = "PaymentsFOrm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RestoSMK - Payment";
            Load += PaymentsFOrm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private Label label1;
        private TextBox txt_total;
        private TextBox txt_dp;
        private Label label2;
        private Label label3;
        private ComboBox txt_metode;
        private Button btn_pay;
    }
}