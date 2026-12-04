namespace CoffeStore
{
    partial class FormMain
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
            lbNameShop = new Label();
            pnlTenShop = new Panel();
            btnBanHang = new Button();
            btnNhanVien = new Button();
            btnDoanhThu = new Button();
            btnDangXuat = new Button();
            pnlLogo = new Panel();
            ptbLogo = new PictureBox();
            pnlThongTin = new Panel();
            pnlTenShop.SuspendLayout();
            pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ptbLogo).BeginInit();
            SuspendLayout();
            // 
            // lbNameShop
            // 
            lbNameShop.AutoSize = true;
            lbNameShop.BackColor = Color.Sienna;
            lbNameShop.BorderStyle = BorderStyle.FixedSingle;
            lbNameShop.Font = new Font("Segoe UI", 48F, FontStyle.Italic, GraphicsUnit.Point, 163);
            lbNameShop.ForeColor = Color.Gold;
            lbNameShop.Location = new Point(639, 0);
            lbNameShop.Name = "lbNameShop";
            lbNameShop.Size = new Size(460, 108);
            lbNameShop.TabIndex = 0;
            lbNameShop.Text = "Coffee Shop";
            // 
            // pnlTenShop
            // 
            pnlTenShop.BackColor = Color.Sienna;
            pnlTenShop.Controls.Add(lbNameShop);
            pnlTenShop.Dock = DockStyle.Top;
            pnlTenShop.Location = new Point(0, 0);
            pnlTenShop.Name = "pnlTenShop";
            pnlTenShop.Size = new Size(1613, 94);
            pnlTenShop.TabIndex = 3;
            // 
            // btnBanHang
            // 
            btnBanHang.FlatStyle = FlatStyle.Flat;
            btnBanHang.Location = new Point(30, 309);
            btnBanHang.Name = "btnBanHang";
            btnBanHang.Size = new Size(191, 29);
            btnBanHang.TabIndex = 4;
            btnBanHang.Text = "Bán hàng";
            btnBanHang.UseVisualStyleBackColor = true;
            // 
            // btnNhanVien
            // 
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Location = new Point(30, 372);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(191, 29);
            btnNhanVien.TabIndex = 5;
            btnNhanVien.Text = "Nhân Viên";
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnDoanhThu
            // 
            btnDoanhThu.FlatStyle = FlatStyle.Flat;
            btnDoanhThu.Location = new Point(30, 443);
            btnDoanhThu.Name = "btnDoanhThu";
            btnDoanhThu.Size = new Size(191, 29);
            btnDoanhThu.TabIndex = 6;
            btnDoanhThu.Text = "Doanh thu";
            btnDoanhThu.UseVisualStyleBackColor = true;
            btnDoanhThu.Click += btnDoanhThu_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Location = new Point(30, 513);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(191, 29);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = true;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(ptbLogo);
            pnlLogo.Controls.Add(btnBanHang);
            pnlLogo.Controls.Add(btnNhanVien);
            pnlLogo.Controls.Add(btnDangXuat);
            pnlLogo.Controls.Add(btnDoanhThu);
            pnlLogo.Dock = DockStyle.Left;
            pnlLogo.Location = new Point(0, 94);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(250, 598);
            pnlLogo.TabIndex = 8;
            pnlLogo.Paint += panel2_Paint;
            // 
            // ptbLogo
            // 
            ptbLogo.Dock = DockStyle.Top;
            ptbLogo.Image = Properties.Resources.CoffeeShop;
            ptbLogo.Location = new Point(0, 0);
            ptbLogo.Name = "ptbLogo";
            ptbLogo.Padding = new Padding(10, 10, 10, 0);
            ptbLogo.Size = new Size(250, 273);
            ptbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            ptbLogo.TabIndex = 8;
            ptbLogo.TabStop = false;
            // 
            // pnlThongTin
            // 
            pnlThongTin.Dock = DockStyle.Fill;
            pnlThongTin.Location = new Point(250, 94);
            pnlThongTin.Name = "pnlThongTin";
            pnlThongTin.Size = new Size(1363, 598);
            pnlThongTin.TabIndex = 9;
            pnlThongTin.Paint += pnlThongTin_Paint;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1613, 692);
            Controls.Add(pnlThongTin);
            Controls.Add(pnlLogo);
            Controls.Add(pnlTenShop);
            Name = "FormMain";
            Text = "FormMain";
            Load += FormMain_Load;
            pnlTenShop.ResumeLayout(false);
            pnlTenShop.PerformLayout();
            pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ptbLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lbNameShop;
        private Panel pnlTenShop;
        private Button btnBanHang;
        private Button btnNhanVien;
        private Button btnDoanhThu;
        private Button btnDangXuat;
        private Panel pnlLogo;
        private PictureBox ptbLogo;
        private Panel pnlThongTin;
    }
}