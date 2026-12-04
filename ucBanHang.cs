using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq; 

namespace CoffeStore
{
    public partial class ucBanHang : UserControl
    {
        private Button selectedTable = null; // Bàn đang được chọn
        private Dictionary<string, List<ListViewItem>> tableOrders = new Dictionary<string, List<ListViewItem>>(); // Lưu trữ đơn hàng theo bàn

        // Khởi tạo UserControl
        public ucBanHang()
        {
            InitializeComponent();
            LoadBanAn();
            LoadFoodList();
        }

        // Nạp danh sách bàn
        void LoadBanAn() //lấy danh sách bàn
        {
            flbTable.Controls.Clear();
            for (int i = 1; i <= 15; i++) // Giả sử có 15 bàn
            {
                Button btn = new Button() { Width = 85, Height = 85 }; 
                btn.Text = "Bàn " + i;
                btn.BackColor = Color.LightSkyBlue;
                btn.Font = new Font("Arial", 10, FontStyle.Bold);

                btn.Click += (s, e) => {
                    foreach (Control ct in flbTable.Controls)
                    {
                        if (ct is Button b)
                        {
                            if (tableOrders.ContainsKey(b.Text)) b.BackColor = Color.Tomato; // Bàn có đơn hàng 
                            else b.BackColor = Color.LightSkyBlue; // Bàn trống
                        }
                    }
                    btn.BackColor = Color.Orange;
                    selectedTable = btn;
                    ShowBill(btn.Text);
                };
                flbTable.Controls.Add(btn);
            }
        }

        // Hiển thị hóa đơn cho bàn đã chọn
        void ShowBill(string tableName)
        {
            listView1.Items.Clear();
            if (tableOrders.ContainsKey(tableName)) // Kiểm tra nếu bàn có đơn hàng
            {
                foreach (ListViewItem item in tableOrders[tableName]) // Thêm từng món vào ListView
                {
                    listView1.Items.Add((ListViewItem)item.Clone()); 
                }
            }
        }

        // Nạp danh sách món ăn
        void LoadFoodList()
        {
            cbFood.Items.Clear();
            cbFood.Items.AddRange(new string[] { "Cà phê đá", "Cà phê sữa", "Trà đào", "Nước cam" });
            cbFood.SelectedIndex = 0;
        }

        // Sự kiện thêm món ăn vào bàn
        private void btnAddFood_Click(object sender, EventArgs e)
        {
            if (selectedTable == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!");
                return;
            }

            string foodName = cbFood.Text;
            int count = (int)nmFoodCount.Value;
            double price = 30000;
            double totalPrice = count * price;

            ListViewItem lvi = new ListViewItem(foodName);
            lvi.SubItems.Add(count.ToString());
            lvi.SubItems.Add(price.ToString("N0"));
            lvi.SubItems.Add(totalPrice.ToString("N0"));

            if (!tableOrders.ContainsKey(selectedTable.Text)) // Nếu bàn chưa có đơn hàng
            {
                tableOrders[selectedTable.Text] = new List<ListViewItem>(); // Tạo danh sách mới cho bàn
            }
            tableOrders[selectedTable.Text].Add(lvi); // Thêm món vào đơn hàng của bàn

            ShowBill(selectedTable.Text); // Cập nhật hiển thị hóa đơn
            selectedTable.BackColor = Color.Orange;
        }

        // Sự kiện thanh toán
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (selectedTable == null || listView1.Items.Count == 0) return;

            if (MessageBox.Show("Xác nhận thanh toán cho " + selectedTable.Text + "?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                try
                {
                    double total = 0;
                    foreach (ListViewItem item in listView1.Items)
                    {
                        // Lấy giá trị chuỗi, bỏ hết ký tự không phải số
                        string rawValue = item.SubItems[3].Text.Replace(".", "").Replace(",", "").Replace("VNĐ", "").Trim();

                        if (double.TryParse(rawValue, out double itemTotal))
                        {
                            total += itemTotal;
                        }
                    }

                    // LƯU VÀO KHO DỮ LIỆU TĨNH
                    DataStorage.HistoryInvoices.Add(new Invoice
                    {
                        TenBan = selectedTable.Text,
                        ThoiGian = DateTime.Now,
                        TongTien = total
                    });

                    // Thông báo để bạn biết chắc chắn dữ liệu đã được lưu
                    MessageBox.Show($"Thanh toán thành công {selectedTable.Text}!\nTổng tiền: {total:N0} VNĐ", "Thành công");

                    // Sau khi lưu thành công mới xóa dữ liệu hiển thị
                    listView1.Items.Clear();

                    if (tableOrders.ContainsKey(selectedTable.Text))
                        tableOrders.Remove(selectedTable.Text);

                    selectedTable.BackColor = Color.LightSkyBlue;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi trong quá trình thanh toán: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}