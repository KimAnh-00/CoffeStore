using System;
using System.Collections.Generic;
using System.Linq;

namespace CoffeStore
{
    // Kho lưu trữ dữ liệu tĩnh cho toàn ứng dụng
    public static class DataStorage
    {
        // Kho lưu trữ Hóa đơn (Cho trang Doanh thu)
        public static List<Invoice> HistoryInvoices = new List<Invoice>();

        // Kho lưu trữ Nhân viên (Cho trang Nhân viên)
        public static List<Staff> ListStaff = new List<Staff>()
        {
            new Staff { MaNV = "NV01", TenNV = "Nguyễn Văn A", ChucVu = "Pha chế", SoDT = "0901234567" },
            new Staff { MaNV = "NV02", TenNV = "Trần Thị B", ChucVu = "Phục vụ", SoDT = "0904567890" }
        };
    }

    // Định nghĩa đối tượng Hóa đơn
    public class Invoice
    {
        public string TenBan { get; set; }
        public DateTime ThoiGian { get; set; }
        public double TongTien { get; set; }
    }

    // Định nghĩa đối tượng Nhân viên
    public class Staff
    {
        public string MaNV { get; set; }
        public string TenNV { get; set; }
        public string ChucVu { get; set; }
        public string SoDT { get; set; }
    }
}