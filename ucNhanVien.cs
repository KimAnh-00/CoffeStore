using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace CoffeStore
{
    public partial class ucNhanVien : UserControl
    {
        public ucNhanVien()
        {
            InitializeComponent();
            // Tự động nạp danh sách nhân viên ngay khi trang vừa hiện lên
            LoadStaffData(); 
        }

        // Hàm đổ dữ liệu từ DataStorage vào bảng DataGridView
        public void LoadStaffData() //Lấy dữ liệu từ DataStorage đổ vào dgvNhanVien
        {
            dgvNhanVien.DataSource = null; // Reset lại nguồn dữ liệu
            dgvNhanVien.DataSource = DataStorage.ListStaff.ToList(); // Lấy danh sách từ kho

            // Định dạng tiêu đề cột cho chuyên nghiệp giống trang Doanh thu
            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã Nhân Viên";
                dgvNhanVien.Columns["TenNV"].HeaderText = "Họ và Tên";
                dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức Vụ";
                dgvNhanVien.Columns["SoDT"].HeaderText = "Số Điện Thoại";

                // Ép các cột tự giãn rộng cho khít bảng
                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        // Sự kiện khi nhấn nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng đã nhập mã và tên chưa
            if (string.IsNullOrEmpty(txtMNV.Text) || string.IsNullOrEmpty(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã và Tên nhân viên!");
                return;
            }

            // Tạo đối tượng nhân viên mới dựa trên thông tin từ TextBox
            Staff nv = new Staff
            {
                MaNV = txtMNV.Text,
                TenNV = txtHoTen.Text,
                ChucVu = txtChucVu.Text,
                SoDT = txtPhone.Text
            };

            // Lưu vào danh sách tĩnh trong DataStorage
            DataStorage.ListStaff.Add(nv);

            // Cập nhật lại bảng hiển thị và xóa trắng các ô nhập
            LoadStaffData();
            ClearInput();
            MessageBox.Show("Thêm nhân viên thành công!");
        }

        // Sự kiện khi nhấn nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang chọn dòng nào trong bảng không
            if (dgvNhanVien.CurrentRow != null)
            {
                // Lấy đối tượng nhân viên của dòng đang chọn
                var nv = dgvNhanVien.CurrentRow.DataBoundItem as Staff;

                if (nv != null)
                {
                    // Xóa khỏi danh sách tĩnh
                    DataStorage.ListStaff.Remove(nv);
                    LoadStaffData(); // Nạp lại bảng
                    MessageBox.Show("Đã xóa nhân viên thành công!");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa trong bảng!");
            }
        }

        // Hàm phụ dùng để làm sạch các ô nhập liệu sau khi thêm
        private void ClearInput()
        {
            // Phải viết đúng tên bạn đã đặt trong phần Design
            txtMNV.Clear();
            txtHoTen.Clear();
            txtChucVu.Clear();
            txtPhone.Clear();
            txtMNV.Focus();
        }
    }
}