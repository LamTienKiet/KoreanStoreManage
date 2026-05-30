namespace KoreaStore
{
    partial class ManageProduct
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
            panel1 = new Panel();
            panel4 = new Panel();
            btnFind = new Button();
            label7 = new Label();
            txtFind = new TextBox();
            dataGridView1 = new DataGridView();
            panel3 = new Panel();
            btnAddIngre = new Button();
            txtSL = new TextBox();
            cbIngre = new ComboBox();
            label10 = new Label();
            label9 = new Label();
            cbTenMon = new ComboBox();
            label8 = new Label();
            btnStopAction = new Button();
            btnUpload = new Button();
            picFood = new PictureBox();
            cbFoodType = new ComboBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            txtDescription = new TextBox();
            txtTenMon = new TextBox();
            txtGia = new TextBox();
            txtMaMon = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFood).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(2043, 1193);
            panel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = Color.SeaShell;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(btnFind);
            panel4.Controls.Add(label7);
            panel4.Controls.Add(txtFind);
            panel4.Location = new Point(530, 111);
            panel4.Name = "panel4";
            panel4.Size = new Size(1504, 55);
            panel4.TabIndex = 19;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.DarkSalmon;
            btnFind.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnFind.Location = new Point(667, 7);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(149, 41);
            btnFind.TabIndex = 18;
            btnFind.Text = "Tìm kiếm";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Maiandra GD", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(24, 10);
            label7.Name = "label7";
            label7.Size = new Size(227, 34);
            label7.TabIndex = 19;
            label7.Text = "Nhập thông tin:";
            // 
            // txtFind
            // 
            txtFind.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtFind.Location = new Point(263, 7);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(386, 41);
            txtFind.TabIndex = 18;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(530, 172);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1504, 1011);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridview1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel3.BackColor = Color.Ivory;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(btnAddIngre);
            panel3.Controls.Add(txtSL);
            panel3.Controls.Add(cbIngre);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(label9);
            panel3.Controls.Add(cbTenMon);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(btnStopAction);
            panel3.Controls.Add(btnUpload);
            panel3.Controls.Add(picFood);
            panel3.Controls.Add(cbFoodType);
            panel3.Controls.Add(btnUpdate);
            panel3.Controls.Add(btnDelete);
            panel3.Controls.Add(btnAdd);
            panel3.Controls.Add(txtDescription);
            panel3.Controls.Add(txtTenMon);
            panel3.Controls.Add(txtGia);
            panel3.Controls.Add(txtMaMon);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            panel3.Location = new Point(3, 111);
            panel3.Name = "panel3";
            panel3.Size = new Size(521, 1079);
            panel3.TabIndex = 1;
            // 
            // btnAddIngre
            // 
            btnAddIngre.Location = new Point(159, 1019);
            btnAddIngre.Name = "btnAddIngre";
            btnAddIngre.Size = new Size(272, 51);
            btnAddIngre.TabIndex = 24;
            btnAddIngre.Text = "Thêm Nguyên Liệu";
            btnAddIngre.UseVisualStyleBackColor = true;
            btnAddIngre.Click += btnAddIngre_Click;
            // 
            // txtSL
            // 
            txtSL.Location = new Point(186, 961);
            txtSL.Name = "txtSL";
            txtSL.Size = new Size(311, 41);
            txtSL.TabIndex = 23;
            // 
            // cbIngre
            // 
            cbIngre.Font = new Font("Lucida Fax", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbIngre.FormattingEnabled = true;
            cbIngre.Location = new Point(186, 893);
            cbIngre.Name = "cbIngre";
            cbIngre.Size = new Size(311, 40);
            cbIngre.TabIndex = 22;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(25, 961);
            label10.Name = "label10";
            label10.Size = new Size(128, 34);
            label10.TabIndex = 21;
            label10.Text = "Số lượng";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(9, 896);
            label9.Name = "label9";
            label9.Size = new Size(181, 34);
            label9.TabIndex = 20;
            label9.Text = "Nguyên Liệu";
            // 
            // cbTenMon
            // 
            cbTenMon.Font = new Font("Lucida Fax", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbTenMon.FormattingEnabled = true;
            cbTenMon.Location = new Point(186, 825);
            cbTenMon.Name = "cbTenMon";
            cbTenMon.Size = new Size(311, 40);
            cbTenMon.TabIndex = 19;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(50, 825);
            label8.Name = "label8";
            label8.Size = new Size(137, 34);
            label8.TabIndex = 18;
            label8.Text = "Tên Món";
            // 
            // btnStopAction
            // 
            btnStopAction.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnStopAction.Location = new Point(348, 637);
            btnStopAction.Name = "btnStopAction";
            btnStopAction.Size = new Size(146, 91);
            btnStopAction.TabIndex = 17;
            btnStopAction.Text = "Hủy thao tác";
            btnStopAction.UseVisualStyleBackColor = true;
            btnStopAction.Click += btnStopAction_Click;
            // 
            // btnUpload
            // 
            btnUpload.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnUpload.Location = new Point(348, 514);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(149, 97);
            btnUpload.TabIndex = 16;
            btnUpload.Text = "Upload Image";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // picFood
            // 
            picFood.Image = Properties.Resources.canh_dep_han_quoc_6;
            picFood.Location = new Point(38, 494);
            picFood.Name = "picFood";
            picFood.Size = new Size(285, 271);
            picFood.SizeMode = PictureBoxSizeMode.StretchImage;
            picFood.TabIndex = 15;
            picFood.TabStop = false;
            // 
            // cbFoodType
            // 
            cbFoodType.FormattingEnabled = true;
            cbFoodType.Items.AddRange(new object[] { "L01", "L02", "L03", "L04", "L05", "L06", "L07", "L11" });
            cbFoodType.Location = new Point(162, 16);
            cbFoodType.Name = "cbFoodType";
            cbFoodType.Size = new Size(302, 42);
            cbFoodType.TabIndex = 14;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnUpdate.Location = new Point(348, 392);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(149, 97);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnDelete.Location = new Point(193, 392);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(149, 97);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnAdd.Location = new Point(38, 392);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(149, 97);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtDescription.Location = new Point(162, 234);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(302, 152);
            txtDescription.TabIndex = 10;
            // 
            // txtTenMon
            // 
            txtTenMon.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtTenMon.Location = new Point(159, 121);
            txtTenMon.Name = "txtTenMon";
            txtTenMon.Size = new Size(302, 41);
            txtTenMon.TabIndex = 9;
            // 
            // txtGia
            // 
            txtGia.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtGia.Location = new Point(159, 178);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(302, 41);
            txtGia.TabIndex = 8;
            // 
            // txtMaMon
            // 
            txtMaMon.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtMaMon.Location = new Point(162, 68);
            txtMaMon.Name = "txtMaMon";
            txtMaMon.Size = new Size(302, 41);
            txtMaMon.TabIndex = 7;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label6.Location = new Point(38, 234);
            label6.Name = "label6";
            label6.Size = new Size(115, 34);
            label6.TabIndex = 5;
            label6.Text = "Mô Tả:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label5.Location = new Point(83, 178);
            label5.Name = "label5";
            label5.Size = new Size(70, 34);
            label5.TabIndex = 4;
            label5.Text = "Gía:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label4.Location = new Point(9, 124);
            label4.Name = "label4";
            label4.Size = new Size(147, 34);
            label4.TabIndex = 3;
            label4.Text = "Tên Món:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label3.Location = new Point(16, 71);
            label3.Name = "label3";
            label3.Size = new Size(140, 34);
            label3.TabIndex = 2;
            label3.Text = "Mã Món:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label2.Location = new Point(22, 19);
            label2.Name = "label2";
            label2.Size = new Size(134, 34);
            label2.TabIndex = 1;
            label2.Text = "Mã Loại:";
            label2.Click += label2_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.PaleGreen;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(2040, 102);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(1030, 17);
            label1.Name = "label1";
            label1.Size = new Size(440, 62);
            label1.TabIndex = 0;
            label1.Text = "Quản Lý Món Ăn";
            // 
            // ManageProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2049, 1198);
            Controls.Add(panel1);
            Name = "ManageProduct";
            Text = "ManageProduct1";
            Load += ManageProduct_Load;
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFood).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel3;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox txtDescription;
        private TextBox txtTenMon;
        private TextBox txtGia;
        private TextBox txtMaMon;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Panel panel2;
        private Label label1;
        private Button btnUpload;
        private PictureBox picFood;
        private ComboBox cbFoodType;
        private Panel panel4;
        private Button btnStopAction;
        private TextBox txtFind;
        private Label label7;
        private Button btnFind;
        private Button btnAddIngre;
        private TextBox txtSL;
        private ComboBox cbIngre;
        private Label label10;
        private Label label9;
        private ComboBox cbTenMon;
        private Label label8;
    }
}