using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CoffeStore
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        // Hàm dùng để nạp các trang chức năng vào Panel chính bên phải
        private void showControl(Control ctrl)
        {
            pnlThongTin.Controls.Clear(); // Xóa trang cũ
            ctrl.Dock = DockStyle.Fill; // Tràn đầy panel
            pnlThongTin.Controls.Add(ctrl); // Thêm trang mới
            ctrl.BringToFront(); // Đưa lên phía trước
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // Hiển thị trang Bán hàng mặc định khi vừa mở ứng dụng
            showControl(new ucBanHang());
        }

        // Nút Bán hàng
        private void button3_Click(object sender, EventArgs e)
        {
            showControl(new ucBanHang());
        }

        // Nút Nhân viên (Bạn cần gán sự kiện Click cho nút này trong Design)
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            // Khởi tạo trang Nhân viên
            ucNhanVien uc = new ucNhanVien();

            // Hiển thị lên panel chính
            showControl(uc);

            // Nạp dữ liệu nhân viên từ kho DataStorage vào bảng
            uc.LoadStaffData();
        }

        //  Nút Doanh thu
        private void btnDoanhThu_Click(object sender, EventArgs e)
        {
            // Khởi tạo trang Doanh thu
            ucDoanhThu uc = new ucDoanhThu();

            // Hiển thị lên panel chính
            showControl(uc);

            // Nạp dữ liệu doanh thu lên bảng DataGridView ngay lập tức
            uc.LoadRevenue();
        }

        // Nút Đăng xuất
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại xác nhận
            DialogResult dr = MessageBox.Show("Bạn có muốn thoát chương trình không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // Các sự kiện Paint hoặc Click vào logo có thể để trống hoặc xóa nếu không dùng
        private void ptbLogo_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void pnlThongTin_Paint(object sender, PaintEventArgs e) { }
    }
}