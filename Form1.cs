using System;
using System.Windows.Forms;
using CoffeStore.BUS; 

namespace CoffeStore
{
    public partial class Form1 : Form
    {
        // Khởi tạo lớp nghiệp vụ
        private AccountService accService = new AccountService();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = tbxUser.Text;
            string password = txbPass.Text;

            // Kiểm tra đăng nhập qua lớp BUS
            if (accService.CheckLogin(username, password))
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                this.Hide(); // Ẩn form đăng nhập
                FormMain main = new FormMain(); // Mở form chính
                main.Show();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi");
            }
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ giao diện vừa nhập
            string username = tbxUser.Text;
            string password = txbPass.Text;

            // Gọi lớp BUS để kiểm tra tài khoản
            if (accService.CheckLogin(username, password))
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo");

                this.Hide(); // Ẩn Form đăng nhập
                FormMain main = new FormMain(); // Mở FormMain (cái có Logo Coffee Shop)
                main.Show();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu rồi!", "Lỗi");
            }
        }
    }
}