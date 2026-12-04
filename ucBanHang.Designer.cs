namespace CoffeStore
{
    partial class ucBanHang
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
            flbTable = new FlowLayoutPanel();
            panel1 = new Panel();
            btnAddFood = new Button();
            nmFoodCount = new NumericUpDown();
            cbFood = new ComboBox();
            btnCheckout = new Button();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nmFoodCount).BeginInit();
            SuspendLayout();
            // 
            // flbTable
            // 
            flbTable.AutoScroll = true;
            flbTable.Dock = DockStyle.Left;
            flbTable.Location = new Point(0, 0);
            flbTable.Name = "flbTable";
            flbTable.Size = new Size(300, 517);
            flbTable.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAddFood);
            panel1.Controls.Add(nmFoodCount);
            panel1.Controls.Add(cbFood);
            panel1.Controls.Add(btnCheckout);
            panel1.Controls.Add(listView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(300, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(519, 517);
            panel1.TabIndex = 1;
            // 
            // btnAddFood
            // 
            btnAddFood.BackColor = Color.Chocolate;
            btnAddFood.Location = new Point(360, 16);
            btnAddFood.Name = "btnAddFood";
            btnAddFood.Size = new Size(134, 28);
            btnAddFood.TabIndex = 3;
            btnAddFood.Text = "Thêm món";
            btnAddFood.UseVisualStyleBackColor = false;
            btnAddFood.Click += btnAddFood_Click;
            // 
            // nmFoodCount
            // 
            nmFoodCount.Location = new Point(191, 17);
            nmFoodCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nmFoodCount.Name = "nmFoodCount";
            nmFoodCount.Size = new Size(150, 27);
            nmFoodCount.TabIndex = 2;
            nmFoodCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cbFood
            // 
            cbFood.FormattingEnabled = true;
            cbFood.Location = new Point(24, 16);
            cbFood.Name = "cbFood";
            cbFood.Size = new Size(151, 28);
            cbFood.TabIndex = 1;
            // 
            // btnCheckout
            // 
            btnCheckout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnCheckout.BackColor = Color.DarkOrange;
            btnCheckout.Location = new Point(315, 484);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(179, 33);
            btnCheckout.TabIndex = 0;
            btnCheckout.Text = "Thanh toán";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnThanhToan_Click;
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.Location = new Point(32, 62);
            listView1.Name = "listView1";
            listView1.Size = new Size(462, 416);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Tên món";
            columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Số lượng";
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Đơn giá";
            columnHeader3.Width = 80;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Thành tiền";
            columnHeader4.Width = 100;
            // 
            // ucBanHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(flbTable);
            Name = "ucBanHang";
            Size = new Size(819, 517);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nmFoodCount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel flbTable;
        private Panel panel1;
        private Button btnCheckout;
        private ComboBox cbFood;
        private NumericUpDown nmFoodCount;
        private Button btnAddFood;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
    }
}
