namespace KoreaStore
{
    partial class AccountForm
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
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label3 = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            label4 = new Label();
            btnAddAccount = new Button();
            btnUpAccount = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            label5 = new Label();
            btnFind = new Button();
            txtFind = new TextBox();
            label6 = new Label();
            panel6 = new Panel();
            btnStopEdit = new Button();
            panel5 = new Panel();
            chkActive = new CheckBox();
            cbRole = new ComboBox();
            cbMaNV = new ComboBox();
            label2 = new Label();
            mmm = new Label();
            bindingSource1 = new BindingSource(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(10, 220);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1328, 776);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridview_CellClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 14F);
            label1.Location = new Point(98, 161);
            label1.Name = "label1";
            label1.Size = new Size(80, 34);
            label1.TabIndex = 1;
            label1.Text = "Role:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 14F);
            label3.Location = new Point(28, 234);
            label3.Name = "label3";
            label3.Size = new Size(161, 34);
            label3.TabIndex = 3;
            label3.Text = "User Name:";
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Maiandra GD", 14F);
            txtUserName.Location = new Point(217, 231);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(350, 41);
            txtUserName.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Maiandra GD", 14F);
            txtPassword.Location = new Point(217, 308);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(350, 41);
            txtPassword.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 14F);
            label4.Location = new Point(47, 311);
            label4.Name = "label4";
            label4.Size = new Size(139, 34);
            label4.TabIndex = 8;
            label4.Text = "Password:";
            // 
            // btnAddAccount
            // 
            btnAddAccount.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnAddAccount.Location = new Point(384, 372);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(147, 93);
            btnAddAccount.TabIndex = 9;
            btnAddAccount.Text = "Thêm tài khoản";
            btnAddAccount.UseVisualStyleBackColor = true;
            btnAddAccount.Click += btnAddAccount_Click;
            // 
            // btnUpAccount
            // 
            btnUpAccount.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnUpAccount.Location = new Point(72, 51);
            btnUpAccount.Name = "btnUpAccount";
            btnUpAccount.Size = new Size(220, 108);
            btnUpAccount.TabIndex = 10;
            btnUpAccount.Text = "Sửa tài khoản";
            btnUpAccount.UseVisualStyleBackColor = true;
            btnUpAccount.Click += btnUpAccount_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FloralWhite;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnFind);
            panel1.Controls.Add(txtFind);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1945, 1062);
            panel1.TabIndex = 13;
            // 
            // panel2
            // 
            panel2.BackColor = Color.MintCream;
            panel2.Controls.Add(label5);
            panel2.Location = new Point(0, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1939, 119);
            panel2.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Maiandra GD", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.SeaGreen;
            label5.Location = new Point(705, 4);
            label5.Name = "label5";
            label5.Size = new Size(677, 86);
            label5.TabIndex = 0;
            label5.Text = "Quản Lý Tài Khoản";
            // 
            // btnFind
            // 
            btnFind.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnFind.Location = new Point(688, 176);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(187, 37);
            btnFind.TabIndex = 17;
            btnFind.Text = "Tìm Kiếm";
            btnFind.UseVisualStyleBackColor = true;
            btnFind.Click += btnFind_Click;
            // 
            // txtFind
            // 
            txtFind.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            txtFind.Location = new Point(253, 173);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(429, 41);
            txtFind.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            label6.Location = new Point(22, 176);
            label6.Name = "label6";
            label6.Size = new Size(236, 34);
            label6.TabIndex = 15;
            label6.Text = "Nhập thông tin: ";
            // 
            // panel6
            // 
            panel6.BackColor = Color.MintCream;
            panel6.BorderStyle = BorderStyle.Fixed3D;
            panel6.Controls.Add(btnStopEdit);
            panel6.Controls.Add(btnUpAccount);
            panel6.Location = new Point(1347, 751);
            panel6.Name = "panel6";
            panel6.Size = new Size(592, 245);
            panel6.TabIndex = 14;
            // 
            // btnStopEdit
            // 
            btnStopEdit.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnStopEdit.Location = new Point(316, 51);
            btnStopEdit.Name = "btnStopEdit";
            btnStopEdit.Size = new Size(203, 108);
            btnStopEdit.TabIndex = 11;
            btnStopEdit.Text = "Hủy thao tác";
            btnStopEdit.UseVisualStyleBackColor = true;
            btnStopEdit.Click += btnStopEdit_Click;
            // 
            // panel5
            // 
            panel5.BackColor = Color.MintCream;
            panel5.BorderStyle = BorderStyle.Fixed3D;
            panel5.Controls.Add(chkActive);
            panel5.Controls.Add(btnAddAccount);
            panel5.Controls.Add(cbRole);
            panel5.Controls.Add(cbMaNV);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(label1);
            panel5.Controls.Add(txtPassword);
            panel5.Controls.Add(mmm);
            panel5.Controls.Add(txtUserName);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label3);
            panel5.Location = new Point(1347, 220);
            panel5.Name = "panel5";
            panel5.Size = new Size(592, 525);
            panel5.TabIndex = 13;
            // 
            // chkActive
            // 
            chkActive.AutoSize = true;
            chkActive.Font = new Font("Maiandra GD", 14F);
            chkActive.Location = new Point(217, 400);
            chkActive.Name = "chkActive";
            chkActive.Size = new Size(117, 38);
            chkActive.TabIndex = 13;
            chkActive.Text = "Active";
            chkActive.UseVisualStyleBackColor = true;
            // 
            // cbRole
            // 
            cbRole.Font = new Font("Maiandra GD", 14F);
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(217, 153);
            cbRole.Name = "cbRole";
            cbRole.Size = new Size(350, 42);
            cbRole.TabIndex = 12;
            // 
            // cbMaNV
            // 
            cbMaNV.Font = new Font("Maiandra GD", 14F);
            cbMaNV.FormattingEnabled = true;
            cbMaNV.Location = new Point(217, 73);
            cbMaNV.Name = "cbMaNV";
            cbMaNV.Size = new Size(350, 42);
            cbMaNV.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 14F);
            label2.Location = new Point(32, 400);
            label2.Name = "label2";
            label2.Size = new Size(158, 34);
            label2.TabIndex = 10;
            label2.Text = "Trạng Thái:";
            // 
            // mmm
            // 
            mmm.AutoSize = true;
            mmm.Font = new Font("Maiandra GD", 14F);
            mmm.Location = new Point(12, 76);
            mmm.Name = "mmm";
            mmm.Size = new Size(200, 34);
            mmm.TabIndex = 2;
            mmm.Text = "Tên nhân viên:";
            // 
            // AccountForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1950, 1066);
            Controls.Add(panel1);
            Name = "AccountForm";
            Text = "AccountForm";
            Load += AccountForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label3;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Label label4;
        private Button btnAddAccount;
        private Button btnUpAccount;
        private Panel panel1;
        private Label label5;
        private Panel panel6;
        private Panel panel5;
        private BindingSource bindingSource1;
        private Label mmm;
        private Label label2;
        private ComboBox cbMaNV;
        private ComboBox cbRole;
        private CheckBox chkActive;
        private Button btnStopEdit;
        private Button btnFind;
        private TextBox txtFind;
        private Label label6;
        private Panel panel2;
    }
}