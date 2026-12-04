namespace CoffeStore
{
    partial class ucDoanhThu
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
            pnlFilter = new Panel();
            btnThongKe = new Button();
            lbDenNgay = new Label();
            lbTuNgay = new Label();
            dtpToDate = new DateTimePicker();
            dtpFromDate = new DateTimePicker();
            pnlFooter = new Panel();
            lbTongDoanhThu = new Label();
            dgvDoanhThu = new DataGridView();
            pnlFilter.SuspendLayout();
            pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(btnThongKe);
            pnlFilter.Controls.Add(lbDenNgay);
            pnlFilter.Controls.Add(lbTuNgay);
            pnlFilter.Controls.Add(dtpToDate);
            pnlFilter.Controls.Add(dtpFromDate);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Size = new Size(637, 110);
            pnlFilter.TabIndex = 0;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.Chocolate;
            btnThongKe.Location = new Point(502, 54);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(135, 37);
            btnThongKe.TabIndex = 4;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            // 
            // lbDenNgay
            // 
            lbDenNgay.AutoSize = true;
            lbDenNgay.Location = new Point(317, 13);
            lbDenNgay.Name = "lbDenNgay";
            lbDenNgay.Size = new Size(75, 20);
            lbDenNgay.TabIndex = 3;
            lbDenNgay.Text = "Đến ngày:";
            // 
            // lbTuNgay
            // 
            lbTuNgay.AutoSize = true;
            lbTuNgay.Location = new Point(0, 13);
            lbTuNgay.Name = "lbTuNgay";
            lbTuNgay.Size = new Size(65, 20);
            lbTuNgay.TabIndex = 2;
            lbTuNgay.Text = "Từ ngày:";
            // 
            // dtpToDate
            // 
            dtpToDate.Location = new Point(387, 8);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(250, 27);
            dtpToDate.TabIndex = 1;
            dtpToDate.Value = new DateTime(2026, 1, 25, 0, 0, 0, 0);
            // 
            // dtpFromDate
            // 
            dtpFromDate.Location = new Point(61, 8);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(250, 27);
            dtpFromDate.TabIndex = 0;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lbTongDoanhThu);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 335);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(637, 102);
            pnlFooter.TabIndex = 1;
            pnlFooter.Paint += pnlFooter_Paint;
            // 
            // lbTongDoanhThu
            // 
            lbTongDoanhThu.AutoSize = true;
            lbTongDoanhThu.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTongDoanhThu.Location = new Point(460, 64);
            lbTongDoanhThu.Name = "lbTongDoanhThu";
            lbTongDoanhThu.Size = new Size(177, 31);
            lbTongDoanhThu.TabIndex = 0;
            lbTongDoanhThu.Text = "Tổng doanh thu";
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.BackgroundColor = Color.White;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Dock = DockStyle.Fill;
            dgvDoanhThu.Location = new Point(0, 110);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.RowHeadersWidth = 51;
            dgvDoanhThu.Size = new Size(637, 225);
            dgvDoanhThu.TabIndex = 2;
            // 
            // ucDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvDoanhThu);
            Controls.Add(pnlFooter);
            Controls.Add(pnlFilter);
            Name = "ucDoanhThu";
            Size = new Size(637, 437);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFilter;
        private Label lbDenNgay;
        private Label lbTuNgay;
        private DateTimePicker dtpToDate;
        private DateTimePicker dtpFromDate;
        private Panel pnlFooter;
        private DataGridView dgvDoanhThu;
        private Label lbTongDoanhThu;
        private Button btnThongKe;
    }
}
