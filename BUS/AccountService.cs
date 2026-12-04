using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoffeStore.DAO;

namespace CoffeStore.BUS
{
    public class AccountService
    {
        // Khởi tạo đối tượng từ lớp DAO
        private AccountRepository accRepo = new AccountRepository();

        // Hàm xử lý nghiệp vụ đăng nhập
        public bool CheckLogin(string user, string pass)
        {
            // Kiểm tra nghiệp vụ cơ bản trước khi gọi xuống Database
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                return false;
            }

            // Nếu dữ liệu hợp lệ, gọi hàm Login từ DAO để kiểm tra trong SQL
            return accRepo.Login(user, pass);
        }
    }
}
