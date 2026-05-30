namespace KoreaStore
{
    partial class StatisticalForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            panel1 = new Panel();
            panel7 = new Panel();
            label4 = new Label();
            panel6 = new Panel();
            panel5 = new Panel();
            listBoxTopMon = new ListBox();
            chartTop = new System.Windows.Forms.DataVisualization.Charting.Chart();
            label1 = new Label();
            panel4 = new Panel();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            label3 = new Label();
            lblTotalQty = new Label();
            label2 = new Label();
            dtpStart = new DateTimePicker();
            dtpEnd = new DateTimePicker();
            lblTotalRevenue = new Label();
            panel3 = new Panel();
            panel8 = new Panel();
            rbDay = new RadioButton();
            rbWeek = new RadioButton();
            btnThongKe = new Button();
            rbMonth = new RadioButton();
            lblGroupBy = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel7.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartTop).BeginInit();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel8.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.Snow;
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(2129, 1237);
            panel1.TabIndex = 0;
            // 
            // panel7
            // 
            panel7.BackColor = Color.MediumSpringGreen;
            panel7.BorderStyle = BorderStyle.Fixed3D;
            panel7.Controls.Add(label4);
            panel7.Location = new Point(495, 33);
            panel7.Name = "panel7";
            panel7.Size = new Size(1149, 200);
            panel7.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(393, 55);
            label4.Name = "label4";
            label4.Size = new Size(338, 86);
            label4.TabIndex = 0;
            label4.Text = "Thống kê";
            // 
            // panel6
            // 
            panel6.BackColor = Color.SeaShell;
            panel6.BorderStyle = BorderStyle.Fixed3D;
            panel6.Location = new Point(3, 723);
            panel6.Name = "panel6";
            panel6.Size = new Size(486, 514);
            panel6.TabIndex = 11;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Honeydew;
            panel5.BorderStyle = BorderStyle.Fixed3D;
            panel5.Controls.Add(listBoxTopMon);
            panel5.Controls.Add(chartTop);
            panel5.Controls.Add(label1);
            panel5.Location = new Point(3, 33);
            panel5.Name = "panel5";
            panel5.Size = new Size(486, 684);
            panel5.TabIndex = 10;
            // 
            // listBoxTopMon
            // 
            listBoxTopMon.FormattingEnabled = true;
            listBoxTopMon.ItemHeight = 25;
            listBoxTopMon.Location = new Point(16, 69);
            listBoxTopMon.Name = "listBoxTopMon";
            listBoxTopMon.Size = new Size(433, 129);
            listBoxTopMon.TabIndex = 9;
            listBoxTopMon.SelectedIndexChanged += listBoxTopMon_SelectedIndexChanged;
            // 
            // chartTop
            // 
            chartTop.BackColor = Color.Honeydew;
            chartArea1.Name = "ChartArea1";
            chartTop.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartTop.Legends.Add(legend1);
            chartTop.Location = new Point(5, 204);
            chartTop.Name = "chartTop";
            chartTop.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            chartTop.Size = new Size(444, 478);
            chartTop.TabIndex = 8;
            chartTop.Text = "chart1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 20);
            label1.Name = "label1";
            label1.Size = new Size(433, 34);
            label1.TabIndex = 7;
            label1.Text = "Top Món được bán nhiều nhất:";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Honeydew;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(formsPlot1);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(lblTotalQty);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(dtpStart);
            panel4.Controls.Add(dtpEnd);
            panel4.Controls.Add(lblTotalRevenue);
            panel4.Location = new Point(495, 239);
            panel4.Name = "panel4";
            panel4.Size = new Size(1149, 990);
            panel4.TabIndex = 9;
            // 
            // formsPlot1
            // 
            formsPlot1.DisplayScale = 1.5F;
            formsPlot1.Location = new Point(20, 155);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(1110, 784);
            formsPlot1.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(832, 27);
            label3.Name = "label3";
            label3.Size = new Size(212, 34);
            label3.TabIndex = 15;
            label3.Text = "Tổng số lượng:";
            // 
            // lblTotalQty
            // 
            lblTotalQty.AutoSize = true;
            lblTotalQty.Font = new Font("Maiandra GD", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalQty.Location = new Point(1037, 27);
            lblTotalQty.Name = "lblTotalQty";
            lblTotalQty.Size = new Size(212, 34);
            lblTotalQty.TabIndex = 0;
            lblTotalQty.Text = "Tổng số lượng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 22);
            label2.Name = "label2";
            label2.Size = new Size(194, 39);
            label2.TabIndex = 14;
            label2.Text = "Doanh Thu:";
            // 
            // dtpStart
            // 
            dtpStart.Location = new Point(32, 88);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(300, 31);
            dtpStart.TabIndex = 12;
            // 
            // dtpEnd
            // 
            dtpEnd.Location = new Point(830, 108);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(300, 31);
            dtpEnd.TabIndex = 13;
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Maiandra GD", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRevenue.Location = new Point(220, 22);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(194, 39);
            lblTotalRevenue.TabIndex = 1;
            lblTotalRevenue.Text = "Doanh Thu:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Honeydew;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(panel8);
            panel3.Controls.Add(lblGroupBy);
            panel3.ForeColor = SystemColors.ControlText;
            panel3.Location = new Point(1650, 33);
            panel3.Name = "panel3";
            panel3.Size = new Size(476, 1196);
            panel3.TabIndex = 8;
            // 
            // panel8
            // 
            panel8.BorderStyle = BorderStyle.Fixed3D;
            panel8.Controls.Add(rbDay);
            panel8.Controls.Add(rbWeek);
            panel8.Controls.Add(btnThongKe);
            panel8.Controls.Add(rbMonth);
            panel8.Location = new Point(20, 69);
            panel8.Name = "panel8";
            panel8.Size = new Size(427, 351);
            panel8.TabIndex = 7;
            // 
            // rbDay
            // 
            rbDay.AutoSize = true;
            rbDay.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            rbDay.Location = new Point(15, 22);
            rbDay.Name = "rbDay";
            rbDay.Size = new Size(302, 38);
            rbDay.TabIndex = 6;
            rbDay.TabStop = true;
            rbDay.Text = "Thống kê theo ngày";
            rbDay.UseVisualStyleBackColor = true;
            // 
            // rbWeek
            // 
            rbWeek.AutoSize = true;
            rbWeek.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            rbWeek.Location = new Point(18, 75);
            rbWeek.Name = "rbWeek";
            rbWeek.Size = new Size(299, 38);
            rbWeek.TabIndex = 5;
            rbWeek.TabStop = true;
            rbWeek.Text = "Thống kê theo tuần";
            rbWeek.UseVisualStyleBackColor = true;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.PaleGoldenrod;
            btnThongKe.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            btnThongKe.Location = new Point(99, 188);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(245, 140);
            btnThongKe.TabIndex = 3;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // rbMonth
            // 
            rbMonth.AutoSize = true;
            rbMonth.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            rbMonth.Location = new Point(18, 133);
            rbMonth.Name = "rbMonth";
            rbMonth.Size = new Size(312, 38);
            rbMonth.TabIndex = 4;
            rbMonth.TabStop = true;
            rbMonth.Text = "Thống kê theo tháng";
            rbMonth.UseVisualStyleBackColor = true;
            // 
            // lblGroupBy
            // 
            lblGroupBy.AutoSize = true;
            lblGroupBy.Font = new Font("Maiandra GD", 14F, FontStyle.Bold);
            lblGroupBy.Location = new Point(20, 15);
            lblGroupBy.Name = "lblGroupBy";
            lblGroupBy.Size = new Size(175, 34);
            lblGroupBy.TabIndex = 3;
            lblGroupBy.Text = "Nhóm theo:";
            // 
            // panel2
            // 
            panel2.BackColor = Color.Aquamarine;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(2059, 27);
            panel2.TabIndex = 0;
            // 
            // StatisticalForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2133, 1242);
            Controls.Add(panel1);
            Name = "StatisticalForm";
            Text = "StatisticalForm";
            Load += StatisticalForm_Load;
            panel1.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartTop).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel8.ResumeLayout(false);
            panel8.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panel1;
        private Panel panel2;
        private Label lblGroupBy;
        private Label lblTotalRevenue;
        private Label lblTotalQty;
        private RadioButton rbMonth;
        private Button btnThongKe;
        private RadioButton rbDay;
        private RadioButton rbWeek;
        private Label label1;
        private Panel panel3;
        private Panel panel6;
        private Panel panel5;
        private Panel panel4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTop;
        private DateTimePicker dtpEnd;
        private DateTimePicker dtpStart;
        private ListBox listBoxTopMon;
        private Label label2;
        private Panel panel7;
        private Label label3;
        private Panel panel8;
        private Label label4;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
    }
}