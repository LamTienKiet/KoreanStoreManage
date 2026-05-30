namespace KoreaStore
{
    partial class SellProduct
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
            panel1 = new Panel();
            panel7 = new Panel();
            btnPrintBill = new Button();
            btnSaveBill = new Button();
            btnChangeTable = new Button();
            panel3 = new Panel();
            btnNew = new Button();
            txtTotal = new TextBox();
            label4 = new Label();
            btnTienThua = new Button();
            label7 = new Label();
            txtChange = new TextBox();
            txtMoney = new TextBox();
            label5 = new Label();
            button6 = new Button();
            panel5 = new Panel();
            pnlBot = new Panel();
            btnAll = new Button();
            btnChicken = new Button();
            btnDrink = new Button();
            btnSnack = new Button();
            btnNoodle = new Button();
            btnGrilled = new Button();
            btnHotPot = new Button();
            btnSoup = new Button();
            btnRice = new Button();
            panel8 = new Panel();
            panel9 = new Panel();
            btnMenu = new Button();
            label6 = new Label();
            txtFind = new TextBox();
            btnFind = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel4 = new Panel();
            lblTotal = new Label();
            label2 = new Label();
            btnStopAction = new Button();
            dgvOrder = new DataGridView();
            btnThanhToan = new Button();
            panel2 = new Panel();
            label1 = new Label();
            panel6 = new Panel();
            pictureBox1 = new PictureBox();
            lblTime = new Label();
            lblBill = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            panel1.SuspendLayout();
            panel7.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            pnlBot.SuspendLayout();
            panel8.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Honeydew;
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(button6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(2, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(2170, 1287);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // panel7
            // 
            panel7.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel7.BackColor = SystemColors.InactiveBorder;
            panel7.Controls.Add(btnPrintBill);
            panel7.Controls.Add(btnSaveBill);
            panel7.Controls.Add(btnChangeTable);
            panel7.Location = new Point(880, 1177);
            panel7.Name = "panel7";
            panel7.Size = new Size(1279, 110);
            panel7.TabIndex = 14;
            // 
            // btnPrintBill
            // 
            btnPrintBill.BackColor = Color.PeachPuff;
            btnPrintBill.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            btnPrintBill.Location = new Point(917, 21);
            btnPrintBill.Name = "btnPrintBill";
            btnPrintBill.Size = new Size(159, 125);
            btnPrintBill.TabIndex = 6;
            btnPrintBill.Text = "Xem trước Bill \U0001f9fe";
            btnPrintBill.UseVisualStyleBackColor = false;
            btnPrintBill.Click += btnPrintBill_Click;
            // 
            // btnSaveBill
            // 
            btnSaveBill.BackColor = Color.MediumSpringGreen;
            btnSaveBill.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            btnSaveBill.Location = new Point(18, 21);
            btnSaveBill.Name = "btnSaveBill";
            btnSaveBill.Size = new Size(170, 125);
            btnSaveBill.TabIndex = 12;
            btnSaveBill.Text = "Thanh Toán 💾";
            btnSaveBill.UseVisualStyleBackColor = false;
            btnSaveBill.Click += btnSaveBill_Click;
            // 
            // btnChangeTable
            // 
            btnChangeTable.BackColor = Color.OldLace;
            btnChangeTable.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            btnChangeTable.Location = new Point(1091, 18);
            btnChangeTable.Name = "btnChangeTable";
            btnChangeTable.Size = new Size(156, 125);
            btnChangeTable.TabIndex = 7;
            btnChangeTable.Text = "In Phiếu Bill 🖨";
            btnChangeTable.UseVisualStyleBackColor = false;
            btnChangeTable.Click += btnChangeTable_Click;
            // 
            // panel3
            // 
            panel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel3.BackColor = Color.PaleGreen;
            panel3.Controls.Add(btnNew);
            panel3.Controls.Add(txtTotal);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(btnTienThua);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(txtChange);
            panel3.Controls.Add(txtMoney);
            panel3.Controls.Add(label5);
            panel3.Location = new Point(0, 934);
            panel3.Name = "panel3";
            panel3.Size = new Size(802, 350);
            panel3.TabIndex = 1;
            // 
            // btnNew
            // 
            btnNew.BackColor = SystemColors.ControlLight;
            btnNew.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnNew.Location = new Point(685, 182);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(146, 110);
            btnNew.TabIndex = 10;
            btnNew.Text = "Nhập mới";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Maiandra GD", 14F);
            txtTotal.ForeColor = Color.Red;
            txtTotal.Location = new Point(209, 29);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(442, 41);
            txtTotal.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 14F);
            label4.Location = new Point(60, 32);
            label4.Name = "label4";
            label4.Size = new Size(143, 34);
            label4.TabIndex = 0;
            label4.Text = "Tổng tiền:";
            // 
            // btnTienThua
            // 
            btnTienThua.BackColor = SystemColors.ControlLight;
            btnTienThua.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnTienThua.Location = new Point(685, 40);
            btnTienThua.Name = "btnTienThua";
            btnTienThua.Size = new Size(146, 110);
            btnTienThua.TabIndex = 8;
            btnTienThua.Text = "Tính tiền thừa";
            btnTienThua.UseVisualStyleBackColor = false;
            btnTienThua.Click += btnTienThua_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Maiandra GD", 14F);
            label7.Location = new Point(60, 203);
            label7.Name = "label7";
            label7.Size = new Size(142, 34);
            label7.TabIndex = 8;
            label7.Text = "Tiền thừa:";
            // 
            // txtChange
            // 
            txtChange.Font = new Font("Maiandra GD", 14F);
            txtChange.Location = new Point(209, 200);
            txtChange.Name = "txtChange";
            txtChange.Size = new Size(442, 41);
            txtChange.TabIndex = 6;
            txtChange.Leave += txtChange_Leave;
            // 
            // txtMoney
            // 
            txtMoney.Font = new Font("Maiandra GD", 14F);
            txtMoney.Location = new Point(209, 109);
            txtMoney.Name = "txtMoney";
            txtMoney.Size = new Size(442, 41);
            txtMoney.TabIndex = 5;
            txtMoney.TextChanged += txtMoney_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Maiandra GD", 14F);
            label5.Location = new Point(0, 107);
            label5.Name = "label5";
            label5.Size = new Size(212, 34);
            label5.TabIndex = 1;
            label5.Text = "Tiền khách đưa:";
            // 
            // button6
            // 
            button6.Location = new Point(1782, 1076);
            button6.Name = "button6";
            button6.Size = new Size(8, 8);
            button6.TabIndex = 8;
            button6.Text = "button6";
            button6.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel5.Controls.Add(pnlBot);
            panel5.Controls.Add(panel8);
            panel5.Location = new Point(880, 8);
            panel5.Name = "panel5";
            panel5.Size = new Size(1279, 119);
            panel5.TabIndex = 5;
            panel5.Paint += panel5_Paint;
            // 
            // pnlBot
            // 
            pnlBot.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlBot.BackColor = Color.LightCyan;
            pnlBot.Controls.Add(btnAll);
            pnlBot.Controls.Add(btnChicken);
            pnlBot.Controls.Add(btnDrink);
            pnlBot.Controls.Add(btnSnack);
            pnlBot.Controls.Add(btnNoodle);
            pnlBot.Controls.Add(btnGrilled);
            pnlBot.Controls.Add(btnHotPot);
            pnlBot.Controls.Add(btnSoup);
            pnlBot.Controls.Add(btnRice);
            pnlBot.Location = new Point(3, 59);
            pnlBot.Name = "pnlBot";
            pnlBot.Size = new Size(1276, 57);
            pnlBot.TabIndex = 9;
            // 
            // btnAll
            // 
            btnAll.BackColor = Color.SpringGreen;
            btnAll.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnAll.Location = new Point(15, 3);
            btnAll.Name = "btnAll";
            btnAll.Size = new Size(120, 49);
            btnAll.TabIndex = 8;
            btnAll.Text = "Tất cả";
            btnAll.UseVisualStyleBackColor = false;
            btnAll.Click += btnAll_Click;
            // 
            // btnChicken
            // 
            btnChicken.BackColor = Color.SeaGreen;
            btnChicken.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnChicken.Location = new Point(643, 3);
            btnChicken.Name = "btnChicken";
            btnChicken.Size = new Size(120, 49);
            btnChicken.TabIndex = 7;
            btnChicken.Text = "Gà";
            btnChicken.UseVisualStyleBackColor = false;
            btnChicken.Click += btnChicken_Click;
            // 
            // btnDrink
            // 
            btnDrink.BackColor = Color.SpringGreen;
            btnDrink.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnDrink.Location = new Point(1021, 3);
            btnDrink.Name = "btnDrink";
            btnDrink.Size = new Size(120, 49);
            btnDrink.TabIndex = 6;
            btnDrink.Text = "Đồ uống";
            btnDrink.UseVisualStyleBackColor = false;
            btnDrink.Click += btnDrink_Click;
            // 
            // btnSnack
            // 
            btnSnack.BackColor = Color.SeaGreen;
            btnSnack.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnSnack.Location = new Point(895, 3);
            btnSnack.Name = "btnSnack";
            btnSnack.Size = new Size(120, 49);
            btnSnack.TabIndex = 5;
            btnSnack.Text = "Ăn nhẹ ";
            btnSnack.UseVisualStyleBackColor = false;
            btnSnack.Click += btnSnack_Click;
            // 
            // btnNoodle
            // 
            btnNoodle.BackColor = Color.SpringGreen;
            btnNoodle.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnNoodle.Location = new Point(267, 3);
            btnNoodle.Name = "btnNoodle";
            btnNoodle.Size = new Size(120, 49);
            btnNoodle.TabIndex = 4;
            btnNoodle.Text = "Mì";
            btnNoodle.UseVisualStyleBackColor = false;
            btnNoodle.Click += btnNoodle_Click;
            // 
            // btnGrilled
            // 
            btnGrilled.BackColor = Color.SpringGreen;
            btnGrilled.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnGrilled.Location = new Point(769, 3);
            btnGrilled.Name = "btnGrilled";
            btnGrilled.Size = new Size(120, 49);
            btnGrilled.TabIndex = 3;
            btnGrilled.Text = "Nướng";
            btnGrilled.UseVisualStyleBackColor = false;
            btnGrilled.Click += btnGrilled_Click;
            // 
            // btnHotPot
            // 
            btnHotPot.BackColor = Color.SpringGreen;
            btnHotPot.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnHotPot.Location = new Point(519, 3);
            btnHotPot.Name = "btnHotPot";
            btnHotPot.Size = new Size(120, 49);
            btnHotPot.TabIndex = 2;
            btnHotPot.Text = "Lẩu";
            btnHotPot.UseVisualStyleBackColor = false;
            btnHotPot.Click += btnHotPot_Click;
            // 
            // btnSoup
            // 
            btnSoup.BackColor = Color.SeaGreen;
            btnSoup.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnSoup.Location = new Point(393, 5);
            btnSoup.Name = "btnSoup";
            btnSoup.Size = new Size(120, 49);
            btnSoup.TabIndex = 1;
            btnSoup.Text = "Canh";
            btnSoup.UseVisualStyleBackColor = false;
            btnSoup.Click += btnSoup_Click;
            // 
            // btnRice
            // 
            btnRice.BackColor = Color.SeaGreen;
            btnRice.Font = new Font("Maiandra GD", 10F, FontStyle.Bold);
            btnRice.Location = new Point(141, 3);
            btnRice.Name = "btnRice";
            btnRice.Size = new Size(120, 49);
            btnRice.TabIndex = 0;
            btnRice.Text = "Cơm";
            btnRice.UseVisualStyleBackColor = false;
            btnRice.Click += btnRice_Click;
            // 
            // panel8
            // 
            panel8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel8.BackColor = SystemColors.ControlLightLight;
            panel8.Controls.Add(panel9);
            panel8.Controls.Add(btnMenu);
            panel8.Controls.Add(label6);
            panel8.Controls.Add(txtFind);
            panel8.Controls.Add(btnFind);
            panel8.Location = new Point(3, 0);
            panel8.Name = "panel8";
            panel8.Size = new Size(1276, 58);
            panel8.TabIndex = 8;
            // 
            // panel9
            // 
            panel9.Location = new Point(0, 59);
            panel9.Name = "panel9";
            panel9.Size = new Size(1582, 57);
            panel9.TabIndex = 9;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.LightCyan;
            btnMenu.Dock = DockStyle.Left;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Maiandra GD", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenu.Location = new Point(0, 0);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(350, 58);
            btnMenu.TabIndex = 9;
            btnMenu.Text = "Thực đơn";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Maiandra GD", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(444, 13);
            label6.Name = "label6";
            label6.Size = new Size(195, 29);
            label6.TabIndex = 6;
            label6.Text = "Nhập thông tin:";
            // 
            // txtFind
            // 
            txtFind.Font = new Font("Maiandra GD", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFind.Location = new Point(634, 9);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(439, 36);
            txtFind.TabIndex = 7;
            // 
            // btnFind
            // 
            btnFind.BackColor = Color.SeaGreen;
            btnFind.Font = new Font("Maiandra GD", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFind.ForeColor = SystemColors.InactiveCaptionText;
            btnFind.Location = new Point(1079, 5);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(136, 48);
            btnFind.TabIndex = 4;
            btnFind.Text = "Tìm kiếm";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Location = new Point(880, 131);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1276, 1040);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel4.BackColor = SystemColors.ButtonHighlight;
            panel4.Controls.Add(lblTotal);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(btnStopAction);
            panel4.Controls.Add(dgvOrder);
            panel4.Controls.Add(btnThanhToan);
            panel4.Location = new Point(3, 128);
            panel4.Name = "panel4";
            panel4.Size = new Size(799, 844);
            panel4.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Maiandra GD", 14F);
            lblTotal.Location = new Point(7, 745);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(143, 34);
            lblTotal.TabIndex = 13;
            lblTotal.Text = "Tổng tiền:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 14F);
            label2.Location = new Point(7, 698);
            label2.Name = "label2";
            label2.Size = new Size(143, 34);
            label2.TabIndex = 12;
            label2.Text = "Tổng tiền:";
            // 
            // btnStopAction
            // 
            btnStopAction.BackColor = SystemColors.ControlLight;
            btnStopAction.Font = new Font("Maiandra GD", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStopAction.Location = new Point(583, 698);
            btnStopAction.Name = "btnStopAction";
            btnStopAction.Size = new Size(254, 102);
            btnStopAction.TabIndex = 7;
            btnStopAction.Text = "Hủy ";
            btnStopAction.UseVisualStyleBackColor = false;
            btnStopAction.Click += btnStopAction_Click;
            // 
            // dgvOrder
            // 
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(7, 3);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.RowHeadersWidth = 62;
            dgvOrder.Size = new Size(852, 689);
            dgvOrder.TabIndex = 0;
            dgvOrder.CellEndEdit += dataGridview_EndEdit;
            dgvOrder.CellValueChanged += dataGridview_ValueChange;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = SystemColors.ControlLight;
            btnThanhToan.Font = new Font("Maiandra GD", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThanhToan.Location = new Point(307, 698);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(254, 102);
            btnThanhToan.TabIndex = 6;
            btnThanhToan.Text = "Tính Tiền";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BackColor = Color.PaleGreen;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(lblTime);
            panel2.Controls.Add(lblBill);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(802, 167);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            label1.Location = new Point(23, 78);
            label1.Name = "label1";
            label1.Size = new Size(128, 29);
            label1.TabIndex = 7;
            label1.Text = "Giờ vào : ";
            // 
            // panel6
            // 
            panel6.Controls.Add(pictureBox1);
            panel6.Location = new Point(444, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(355, 127);
            panel6.TabIndex = 6;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources._95231290_me_kyeoung_lee_south_korean_convenience_store_drawings_3;
            pictureBox1.Location = new Point(3, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(405, 127);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            lblTime.Location = new Point(157, 80);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(128, 29);
            lblTime.TabIndex = 4;
            lblTime.Text = "Giờ vào : ";
            // 
            // lblBill
            // 
            lblBill.AutoSize = true;
            lblBill.Font = new Font("Maiandra GD", 12F, FontStyle.Bold);
            lblBill.Location = new Point(23, 24);
            lblBill.Name = "lblBill";
            lblBill.Size = new Size(153, 29);
            lblBill.TabIndex = 1;
            lblBill.Text = "Hóa đơn số:";
            // 
            // SellProduct
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2173, 1288);
            Controls.Add(panel1);
            Name = "SellProduct";
            Text = "ManageProduct";
            Load += ManageProduct_Load;
            panel1.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            pnlBot.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel3;
        private FlowLayoutPanel flowLayoutPanel1;
        private TextBox txtMoney;
        private TextBox txtTotal;
        private Label label5;
        private Label label4;
        private Label lblBill;
        private Button btnNoodle;
        private DataGridView dgvOrder;
        private Button btnThanhToan;
        private Panel panel5;
        private Button btnFind;
        private TextBox txtFind;
        private Label label6;
        private Label label7;
        private TextBox txtChange;
        private Button button6;
        private Button btnPrintBill;
        private Button btnSaveBill;
        private Panel panel7;
        private Panel panel8;
        private Panel panel9;
        private Button btnMenu;
        private Panel pnlBot;
        private Button btnTienThua;
        private Button btnNew;
        private Button btnGrilled;
        private Button btnHotPot;
        private Button btnSoup;
        private Button btnRice;
        private Button btnChicken;
        private Button btnDrink;
        private Button btnSnack;
        private Button btnAll;
        private Label lblTime;
        private System.Windows.Forms.Timer timer1;
        private Button btnChangeTable;
        private Panel panel6;
        private PictureBox pictureBox1;
        private Label label1;
        private Button btnStopAction;
        private Label lblTotal;
        private Label label2;
    }
}