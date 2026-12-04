namespace CoffeStore
{
    partial class ucNhanVien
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
            btnXoa = new Button();
            btnThem = new Button();
            txtPhone = new TextBox();
            txtChucVu = new TextBox();
            lbPhone = new Label();
            lbChucVu = new Label();
            txtHoTen = new TextBox();
            txtMNV = new TextBox();
            lbHoTen = new Label();
            lbMNV = new Label();
            panel2 = new Panel();
            dgvNhanVien = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(txtPhone);
            panel1.Controls.Add(txtChucVu);
            panel1.Controls.Add(lbPhone);
            panel1.Controls.Add(lbChucVu);
            panel1.Controls.Add(txtHoTen);
            panel1.Controls.Add(txtMNV);
            panel1.Controls.Add(lbHoTen);
            panel1.Controls.Add(lbMNV);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(607, 202);
            panel1.TabIndex = 0;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.SteelBlue;
            btnXoa.Location = new Point(327, 166);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.PaleTurquoise;
            btnThem.Location = new Point(222, 166);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 8;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(186, 116);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(235, 27);
            txtPhone.TabIndex = 7;
            // 
            // txtChucVu
            // 
            txtChucVu.Location = new Point(186, 76);
            txtChucVu.Name = "txtChucVu";
            txtChucVu.Size = new Size(235, 27);
            txtChucVu.TabIndex = 6;
            // 
            // lbPhone
            // 
            lbPhone.AutoSize = true;
            lbPhone.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbPhone.Location = new Point(4, 110);
            lbPhone.Name = "lbPhone";
            lbPhone.Size = new Size(153, 31);
            lbPhone.TabIndex = 5;
            lbPhone.Text = "Số điện thoại:";
            // 
            // lbChucVu
            // 
            lbChucVu.AutoSize = true;
            lbChucVu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbChucVu.Location = new Point(50, 70);
            lbChucVu.Name = "lbChucVu";
            lbChucVu.Size = new Size(101, 31);
            lbChucVu.TabIndex = 4;
            lbChucVu.Text = "Chức vụ:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(186, 39);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(235, 27);
            txtHoTen.TabIndex = 3;
            // 
            // txtMNV
            // 
            txtMNV.Location = new Point(186, 6);
            txtMNV.Name = "txtMNV";
            txtMNV.Size = new Size(235, 27);
            txtMNV.TabIndex = 2;
            // 
            // lbHoTen
            // 
            lbHoTen.AutoSize = true;
            lbHoTen.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbHoTen.Location = new Point(41, 31);
            lbHoTen.Name = "lbHoTen";
            lbHoTen.Size = new Size(116, 31);
            lbHoTen.TabIndex = 1;
            lbHoTen.Text = "Họ và tên:";
            // 
            // lbMNV
            // 
            lbMNV.AutoSize = true;
            lbMNV.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMNV.Location = new Point(0, 0);
            lbMNV.Name = "lbMNV";
            lbMNV.Size = new Size(157, 31);
            lbMNV.TabIndex = 0;
            lbMNV.Text = "Mã nhân viên:";
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvNhanVien);
            panel2.Location = new Point(1, 201);
            panel2.Name = "panel2";
            panel2.Size = new Size(607, 144);
            panel2.TabIndex = 1;
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 0);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.Size = new Size(607, 144);
            dgvNhanVien.TabIndex = 0;
            // 
            // ucNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "ucNhanVien";
            Size = new Size(607, 345);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lbHoTen;
        private Label lbMNV;
        private Panel panel2;
        private TextBox txtPhone;
        private TextBox txtChucVu;
        private Label lbPhone;
        private Label lbChucVu;
        private TextBox txtHoTen;
        private TextBox txtMNV;
        private Button btnXoa;
        private Button btnThem;
        private DataGridView dgvNhanVien;
    }
}
