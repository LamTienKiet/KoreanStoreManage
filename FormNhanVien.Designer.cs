namespace KoreaStore
{
    partial class FormNhanVien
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNhanVien));
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            btnStop = new Button();
            txtSalary = new TextBox();
            btnEdit = new Button();
            btnAdd = new Button();
            label9 = new Label();
            comboBox1 = new ComboBox();
            rdFemale = new RadioButton();
            rdMale = new RadioButton();
            label7 = new Label();
            txtMaNV = new TextBox();
            label8 = new Label();
            txtNgaySinh = new TextBox();
            txtCCCD = new TextBox();
            txtSDT = new TextBox();
            txtHoTen = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel4 = new Panel();
            btnFind = new Button();
            txtFind = new TextBox();
            label10 = new Label();
            dataGridView1 = new DataGridView();
            bindingSource1 = new BindingSource(components);
            bindingSource2 = new BindingSource(components);
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1907, 91);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Maiandra GD", 26F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(586, 6);
            label1.Name = "label1";
            label1.Size = new Size(481, 62);
            label1.TabIndex = 0;
            label1.Text = "Quản Lý Nhân Viên";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel2.BackgroundImage = (Image)resources.GetObject("panel2.BackgroundImage");
            panel2.Location = new Point(12, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(149, 1174);
            panel2.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.BackColor = Color.AliceBlue;
            panel3.Controls.Add(btnStop);
            panel3.Controls.Add(txtSalary);
            panel3.Controls.Add(btnEdit);
            panel3.Controls.Add(btnAdd);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(comboBox1);
            panel3.Controls.Add(rdFemale);
            panel3.Controls.Add(rdMale);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(txtMaNV);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(txtNgaySinh);
            panel3.Controls.Add(txtCCCD);
            panel3.Controls.Add(txtSDT);
            panel3.Controls.Add(txtHoTen);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(167, 100);
            panel3.Name = "panel3";
            panel3.Size = new Size(1752, 336);
            panel3.TabIndex = 2;
            // 
            // btnStop
            // 
            btnStop.BackColor = SystemColors.ControlLightLight;
            btnStop.Font = new Font("Tempus Sans ITC", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStop.ForeColor = Color.Black;
            btnStop.Location = new Point(1534, 198);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(188, 107);
            btnStop.TabIndex = 19;
            btnStop.Text = "Hủy";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // txtSalary
            // 
            txtSalary.Font = new Font("Maiandra GD", 14F);
            txtSalary.Location = new Point(963, 210);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(312, 41);
            txtSalary.TabIndex = 18;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.ControlLightLight;
            btnEdit.Font = new Font("Tempus Sans ITC", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.Black;
            btnEdit.Location = new Point(1534, 62);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(188, 107);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "Sửa";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ControlLightLight;
            btnAdd.Font = new Font("Tempus Sans ITC", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(1319, 122);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(188, 108);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label9.Location = new Point(843, 210);
            label9.Name = "label9";
            label9.Size = new Size(89, 29);
            label9.TabIndex = 17;
            label9.Text = "Lương:";
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Maiandra GD", 14F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Nhân Viên", "Thu Ngân", "Phụ Bếp", "Bếp chính" });
            comboBox1.Location = new Point(363, 278);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(312, 42);
            comboBox1.TabIndex = 16;
            // 
            // rdFemale
            // 
            rdFemale.AutoSize = true;
            rdFemale.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            rdFemale.Location = new Point(1099, 272);
            rdFemale.Name = "rdFemale";
            rdFemale.Size = new Size(72, 33);
            rdFemale.TabIndex = 15;
            rdFemale.TabStop = true;
            rdFemale.Text = "Nữ";
            rdFemale.UseVisualStyleBackColor = true;
            rdFemale.CheckedChanged += rdFemale_CheckedChanged;
            // 
            // rdMale
            // 
            rdMale.AutoSize = true;
            rdMale.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            rdMale.Location = new Point(963, 272);
            rdMale.Name = "rdMale";
            rdMale.Size = new Size(92, 33);
            rdMale.TabIndex = 14;
            rdMale.TabStop = true;
            rdMale.Text = "Nam";
            rdMale.UseVisualStyleBackColor = true;
            rdMale.CheckedChanged += rdMale_CheckedChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label7.Location = new Point(866, 272);
            label7.Name = "label7";
            label7.Size = new Size(66, 29);
            label7.TabIndex = 1;
            label7.Text = "Sex :";
            // 
            // txtMaNV
            // 
            txtMaNV.Font = new Font("Maiandra GD", 14F);
            txtMaNV.Location = new Point(361, 54);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(314, 41);
            txtMaNV.TabIndex = 13;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label8.Location = new Point(151, 54);
            label8.Name = "label8";
            label8.Size = new Size(177, 29);
            label8.TabIndex = 12;
            label8.Text = "Mã nhân viên:";
            // 
            // txtNgaySinh
            // 
            txtNgaySinh.Font = new Font("Maiandra GD", 14F);
            txtNgaySinh.Location = new Point(963, 130);
            txtNgaySinh.Name = "txtNgaySinh";
            txtNgaySinh.Size = new Size(312, 41);
            txtNgaySinh.TabIndex = 10;
            // 
            // txtCCCD
            // 
            txtCCCD.Font = new Font("Maiandra GD", 14F);
            txtCCCD.Location = new Point(963, 44);
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(312, 41);
            txtCCCD.TabIndex = 9;
            txtCCCD.TextChanged += txtCCCD_TextChanged;
            txtCCCD.KeyPress += txtCCCD_KeyPress;
            // 
            // txtSDT
            // 
            txtSDT.Font = new Font("Maiandra GD", 14F);
            txtSDT.Location = new Point(359, 207);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(316, 41);
            txtSDT.TabIndex = 7;
            txtSDT.KeyPress += txtSDT_KeyPress;
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Maiandra GD", 14F);
            txtHoTen.Location = new Point(361, 134);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(314, 41);
            txtHoTen.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label6.Location = new Point(799, 140);
            label6.Name = "label6";
            label6.Size = new Size(133, 29);
            label6.TabIndex = 4;
            label6.Text = "Ngày sinh:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label5.Location = new Point(842, 54);
            label5.Name = "label5";
            label5.Size = new Size(90, 29);
            label5.TabIndex = 3;
            label5.Text = "CCCD:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label4.Location = new Point(211, 288);
            label4.Name = "label4";
            label4.Size = new Size(113, 29);
            label4.TabIndex = 2;
            label4.Text = "Chức vụ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label3.Location = new Point(151, 207);
            label3.Name = "label3";
            label3.Size = new Size(173, 29);
            label3.TabIndex = 1;
            label3.Text = "Số điện thoại:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label2.Location = new Point(192, 140);
            label2.Name = "label2";
            label2.Size = new Size(135, 29);
            label2.TabIndex = 0;
            label2.Text = "Họ và tên:";
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel4.BackColor = Color.AliceBlue;
            panel4.Controls.Add(btnFind);
            panel4.Controls.Add(txtFind);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(dataGridView1);
            panel4.Location = new Point(167, 442);
            panel4.Name = "panel4";
            panel4.Size = new Size(1752, 832);
            panel4.TabIndex = 3;
            // 
            // btnFind
            // 
            btnFind.Font = new Font("Maiandra GD", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFind.Location = new Point(617, 24);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(127, 34);
            btnFind.TabIndex = 3;
            btnFind.Text = "Tìm Kiếm";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // txtFind
            // 
            txtFind.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFind.Location = new Point(286, 21);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(314, 37);
            txtFind.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Maiandra GD", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(85, 24);
            label10.Name = "label10";
            label10.Size = new Size(195, 29);
            label10.TabIndex = 1;
            label10.Text = "Nhập thông tin:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(85, 76);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1552, 748);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGrid;
            // 
            // FormNhanVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1931, 1278);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormNhanVien";
            Text = "FormNhanVien";
            Load += FormNhanVien_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private TextBox txtNgaySinh;
        private TextBox txtCCCD;
        private TextBox txtSDT;
        private TextBox txtHoTen;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnAdd;
        private Button btnEdit;
        private DataGridView dataGridView1;
        private TextBox txtMaNV;
        private Label label8;
        private RadioButton rdFemale;
        private RadioButton rdMale;
        private Label label7;
        private ComboBox comboBox1;
        private BindingSource bindingSource1;
        private BindingSource bindingSource2;
        private TextBox txtSalary;
        private Label label9;
        private Button btnFind;
        private TextBox txtFind;
        private Label label10;
        private Button btnStop;
    }
}