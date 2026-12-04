using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoffeStore.DTO;

namespace CoffeStore.DAO
{
    // Kế thừa Connection để sử dụng hàm ExecuteQuery
    public class AccountRepository : Connection
    {
        // Hàm kiểm tra đăng nhập 
        public bool Login(string user, string pass)
        {
            // Câu lệnh SQL truy vấn tài khoản
            string query = "SELECT * FROM Account WHERE UserName = '" + user + "' AND Password = '" + pass + "'";

            DataTable result = ExecuteQuery(query);

            // Nếu bảng trả về có dòng dữ liệu (Rows.Count > 0) là đúng tài khoản
            return result.Rows.Count > 0;
        }
    }
}
