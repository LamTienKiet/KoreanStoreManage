namespace KoreaStore
{
    partial class FormMain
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
            components = new System.ComponentModel.Container();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            panel1 = new Panel();
            btnLogout = new Button();
            panel4 = new Panel();
            pictureBox1 = new PictureBox();
            btnSetting = new Button();
            btnThongKe = new Button();
            btnSanPham = new Button();
            btnNguyenLieu = new Button();
            btnTaiKhoan = new Button();
            btnNhanVien = new Button();
            btnSellProduct = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panelContainer = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            statusStrip1.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(24, 24);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3 });
            statusStrip1.Location = new Point(0, 1143);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1782, 41);
            statusStrip1.TabIndex = 15;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Font = new Font("Maiandra GD", 14F);
            toolStripStatusLabel1.ForeColor = Color.DodgerBlue;
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(263, 34);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Font = new Font("Maiandra GD", 14F);
            toolStripStatusLabel2.ForeColor = Color.DodgerBlue;
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(1236, 34);
            toolStripStatusLabel2.Spring = true;
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Font = new Font("Maiandra GD", 14F);
            toolStripStatusLabel3.ForeColor = Color.DodgerBlue;
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(268, 34);
            toolStripStatusLabel3.Text = "toolStripStatusLabel3";
            // 
            // panel1
            // 
            panel1.BackColor = Color.Honeydew;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(btnSetting);
            panel1.Controls.Add(btnThongKe);
            panel1.Controls.Add(btnSanPham);
            panel1.Controls.Add(btnNguyenLieu);
            panel1.Controls.Add(btnTaiKhoan);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnSellProduct);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 1143);
            panel1.TabIndex = 16;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.PaleGreen;
            btnLogout.BackgroundImage = Properties.Resources.unnamed;
            btnLogout.Font = new Font("Maiandra GD", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.Chocolate;
            btnLogout.Location = new Point(0, 1043);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(311, 93);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "LOG OUT";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel4
            // 
            panel4.Controls.Add(pictureBox1);
            panel4.Location = new Point(3, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(311, 238);
            panel4.TabIndex = 7;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Gemini_Generated_Image_8quqn88quqn88quq;
            pictureBox1.Location = new Point(3, -3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(305, 238);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnSetting
            // 
            btnSetting.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnSetting.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnSetting.ForeColor = Color.Snow;
            btnSetting.Location = new Point(0, 827);
            btnSetting.Name = "btnSetting";
            btnSetting.Size = new Size(311, 93);
            btnSetting.TabIndex = 6;
            btnSetting.Text = "THÔNG TIN CỬA HÀNG";
            btnSetting.UseVisualStyleBackColor = true;
            btnSetting.Click += btnSetting_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnThongKe.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.Snow;
            btnThongKe.Location = new Point(3, 728);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(311, 93);
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "THỐNG KÊ";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnSanPham.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnSanPham.ForeColor = Color.Snow;
            btnSanPham.Location = new Point(3, 629);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(311, 93);
            btnSanPham.TabIndex = 4;
            btnSanPham.Text = "QUẢN LÝ SẢN PHẨM";
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnNguyenLieu
            // 
            btnNguyenLieu.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnNguyenLieu.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnNguyenLieu.ForeColor = Color.Snow;
            btnNguyenLieu.Location = new Point(3, 530);
            btnNguyenLieu.Name = "btnNguyenLieu";
            btnNguyenLieu.Size = new Size(311, 93);
            btnNguyenLieu.TabIndex = 3;
            btnNguyenLieu.Text = "QUẢN LÝ NGUYÊN LIỆU";
            btnNguyenLieu.UseVisualStyleBackColor = true;
            btnNguyenLieu.Click += btnNguyenLieu_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnTaiKhoan.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnTaiKhoan.ForeColor = Color.Snow;
            btnTaiKhoan.Location = new Point(3, 431);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(311, 93);
            btnTaiKhoan.TabIndex = 2;
            btnTaiKhoan.Text = "QUẢN LÝ TÀI KHOẢN";
            btnTaiKhoan.UseVisualStyleBackColor = true;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnNhanVien.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnNhanVien.ForeColor = Color.Snow;
            btnNhanVien.Location = new Point(0, 334);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(311, 93);
            btnNhanVien.TabIndex = 1;
            btnNhanVien.Text = "QUẢN LÝ NHÂN VIÊN";
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnSellProduct
            // 
            btnSellProduct.BackgroundImage = Properties.Resources.phongcachviettravel_vn_han_quoc_5n4d;
            btnSellProduct.Font = new Font("Maiandra GD", 11F, FontStyle.Bold);
            btnSellProduct.ForeColor = Color.Snow;
            btnSellProduct.Location = new Point(3, 235);
            btnSellProduct.Name = "btnSellProduct";
            btnSellProduct.Size = new Size(311, 93);
            btnSellProduct.TabIndex = 0;
            btnSellProduct.Text = "TRANG CHỦ";
            btnSellProduct.UseVisualStyleBackColor = true;
            btnSellProduct.Click += btnSellProduct_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FloralWhite;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(314, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1468, 119);
            panel2.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Matura MT Script Capitals", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(712, -10);
            label1.Name = "label1";
            label1.Size = new Size(990, 127);
            label1.TabIndex = 0;
            label1.Text = "SEOUL SOUL";
            // 
            // panelContainer
            // 
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(314, 119);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(1468, 1024);
            panelContainer.TabIndex = 17;
            panelContainer.Paint += panel3_Paint;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1782, 1184);
            Controls.Add(panelContainer);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(statusStrip1);
            ForeColor = SystemColors.ControlText;
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
        private Panel panel1;
        private Panel panel2;
        private Panel panelContainer;
        private Button btnSetting;
        private Button btnThongKe;
        private Button btnSanPham;
        private Button btnNguyenLieu;
        private Button btnTaiKhoan;
        private Button btnNhanVien;
        private Button btnSellProduct;
        private Label label1;
        private Panel panel4;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private Button btnLogout;
    }
}
