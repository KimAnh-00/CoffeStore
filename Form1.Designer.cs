namespace CoffeStore
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbUser = new Label();
            lbPass = new Label();
            tbxUser = new TextBox();
            txbPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lbUser
            // 
            lbUser.AutoSize = true;
            lbUser.Location = new Point(12, 40);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(144, 28);
            lbUser.TabIndex = 1;
            lbUser.Text = "Tên đăng nhập:";
            // 
            // lbPass
            // 
            lbPass.AutoSize = true;
            lbPass.Location = new Point(58, 85);
            lbPass.Name = "lbPass";
            lbPass.Size = new Size(98, 28);
            lbPass.TabIndex = 2;
            lbPass.Text = "Mật khẩu:";
            // 
            // tbxUser
            // 
            tbxUser.Location = new Point(164, 34);
            tbxUser.Name = "tbxUser";
            tbxUser.Size = new Size(206, 34);
            tbxUser.TabIndex = 3;
            // 
            // txbPass
            // 
            txbPass.Location = new Point(164, 85);
            txbPass.Name = "txbPass";
            txbPass.Size = new Size(206, 34);
            txbPass.TabIndex = 4;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(112, 153);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(159, 40);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 253);
            Controls.Add(btnLogin);
            Controls.Add(txbPass);
            Controls.Add(tbxUser);
            Controls.Add(lbPass);
            Controls.Add(lbUser);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbUser;
        private Label lbPass;
        private TextBox tbxUser;
        private TextBox txbPass;
        private Button btnLogin;
    }
}
