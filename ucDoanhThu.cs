using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CoffeStore; // Đảm bảo đúng namespace để gọi DataStorage

namespace CoffeStore
{
    public partial class ucDoanhThu : UserControl
    {
        public ucDoanhThu()
        {
            InitializeComponent();

            // TỰ ĐỘNG CẬP NHẬT NGÀY KHI MỞ TRANG
            // Đặt mặc định Từ ngày là đầu ngày hôm nay
            dtpFromDate.Value = DateTime.Now.Date;
            // Đặt mặc định Đến ngày là cuối ngày hôm nay
            dtpToDate.Value = DateTime.Now.Date.AddDays(1).AddSeconds(-1);

            // Tự động nạp dữ liệu ngay khi vừa mở trang
            LoadRevenue(); 
        }

        // Hàm này dùng để nạp dữ liệu vào bảng và tính tổng tiền
        public void LoadRevenue() //Lấy dữ liệu từ DataStorage đổ vào dgvDoanhThu
        {
            
            //fromDate lấy 00:00:00, toDate nên lấy 23:59:59
            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1);

            // Truy vấn dữ liệu từ kho tĩnh
            var result = DataStorage.HistoryInvoices
                .Where(x => x.ThoiGian >= fromDate && x.ThoiGian <= toDate)
                .OrderByDescending(x => x.ThoiGian) // Hiện hóa đơn mới nhất lên đầu cho dễ nhìn
                .ToList();

            // Hiển thị lên DataGridView
            dgvDoanhThu.DataSource = null; // Xóa nguồn cũ để ép bảng làm mới
            dgvDoanhThu.DataSource = result;

            // Tính tổng tiền dựa trên danh sách đã lọc
            double sum = result.Sum(x => x.TongTien);
            lbTongDoanhThu.Text = "Tổng doanh thu: " + sum.ToString("N0") + " VNĐ";

            // Định dạng lại các cột để đẹp hơn
            if (dgvDoanhThu.Columns.Count > 0)
            {
                if (dgvDoanhThu.Columns["TenBan"] != null) dgvDoanhThu.Columns["TenBan"].HeaderText = "Tên Bàn";
                if (dgvDoanhThu.Columns["ThoiGian"] != null) dgvDoanhThu.Columns["ThoiGian"].HeaderText = "Thời Gian Thanh Toán";
                if (dgvDoanhThu.Columns["TongTien"] != null)
                {
                    dgvDoanhThu.Columns["TongTien"].HeaderText = "Thành Tiền";
                    dgvDoanhThu.Columns["TongTien"].DefaultCellStyle.Format = "N0"; // Thêm dấu phân cách nghìn
                }

                // Tự động căn chỉnh độ rộng cột cho khít dữ liệu
                dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // Sự kiện Click cho nút Thống kê
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadRevenue();
        }

        private void lbTongDoanhThu_Click(object sender, EventArgs e) { }
        private void pnlFooter_Paint(object sender, PaintEventArgs e) { }
    }
}