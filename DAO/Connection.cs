using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms; // Thêm thư viện này để hiện MessageBox báo lỗi

namespace CoffeStore.DAO
{
    public class Connection
    {
        private string strConn = @"Data Source=.;Initial Catalog=CoffeStore;Integrated Security=True";

        protected SqlConnection conn = null;

        public Connection()
        {
            conn = new SqlConnection(strConn);
        }

        // Mở kết nối
        public void OpenConn()
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                    conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở kết nối SQL: " + ex.Message, "Lỗi kết nối");
            }
        }

        // Đóng kết nối
        public void CloseConn()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        // Hàm lấy dữ liệu (SELECT)
        public DataTable ExecuteQuery(string query)
        {
            DataTable data = new DataTable();
            try
            {
                OpenConn();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(data);
            }
            catch (Exception ex)
            {
                // Thay vì treo máy, chương trình sẽ báo lỗi cụ thể 
                MessageBox.Show("Lỗi truy vấn dữ liệu: " + ex.Message, "Lỗi SQL");
            }
            finally
            {
                CloseConn();
            }
            return data;
        }

        // Hàm thay đổi dữ liệu (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query)
        {
            int result = 0;
            try
            {
                OpenConn();
                SqlCommand cmd = new SqlCommand(query, conn);
                result = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực hiện lệnh SQL: " + ex.Message, "Lỗi SQL");
            }
            finally
            {
                CloseConn();
            }
            return result;
        }
    }
}