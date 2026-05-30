namespace KoreaStore
{
    partial class IngredientForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IngredientForm));
            panel1 = new Panel();
            panel5 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnAdd = new Button();
            cbIngredientType = new ComboBox();
            rbDescription = new RichTextBox();
            txtIngredientName = new TextBox();
            panel6 = new Panel();
            btnUpdateIngre = new Button();
            btnDeleteIngre = new Button();
            btnAddIngre = new Button();
            rbUnitInStock = new RichTextBox();
            txtPrice = new TextBox();
            txtIngredientName1 = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            panel3 = new Panel();
            panel2 = new Panel();
            treeView1 = new TreeView();
            btnDetail = new Button();
            panel4 = new Panel();
            label1 = new Label();
            listView1 = new ListView();
            IngredientName = new ColumnHeader();
            Price = new ColumnHeader();
            UnitInStock = new ColumnHeader();
            imageList1 = new ImageList(components);
            imageList3 = new ImageList(components);
            btnLarge = new Button();
            imageList2 = new ImageList(components);
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(2059, 1173);
            panel1.TabIndex = 0;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Honeydew;
            panel5.BorderStyle = BorderStyle.Fixed3D;
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(label2);
            panel5.Controls.Add(btnAdd);
            panel5.Controls.Add(cbIngredientType);
            panel5.Controls.Add(rbDescription);
            panel5.Controls.Add(txtIngredientName);
            panel5.Location = new Point(10, 10);
            panel5.Name = "panel5";
            panel5.Size = new Size(617, 726);
            panel5.TabIndex = 8;
            panel5.Paint += panel5_Paint;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Maiandra GD", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(20, 234);
            label4.Name = "label4";
            label4.Size = new Size(101, 34);
            label4.TabIndex = 9;
            label4.Text = "Mô tả:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Maiandra GD", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(20, 116);
            label3.Name = "label3";
            label3.Size = new Size(289, 34);
            label3.TabIndex = 8;
            label3.Text = "Loại Nguyên Liệu Mới";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Maiandra GD", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(20, 13);
            label2.Name = "label2";
            label2.Size = new Size(231, 34);
            label2.TabIndex = 7;
            label2.Text = "Loại Nguyên Liệu";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.PaleGreen;
            btnAdd.Font = new Font("Maiandra GD", 12F);
            btnAdd.Location = new Point(168, 514);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(299, 136);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm loại nguyên liệu";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // cbIngredientType
            // 
            cbIngredientType.Font = new Font("Constantia", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbIngredientType.FormattingEnabled = true;
            cbIngredientType.Location = new Point(20, 68);
            cbIngredientType.Name = "cbIngredientType";
            cbIngredientType.Size = new Size(579, 37);
            cbIngredientType.TabIndex = 2;
            cbIngredientType.SelectedIndexChanged += cbIngredientType_SelectedIndexChanged;
            // 
            // rbDescription
            // 
            rbDescription.Font = new Font("Maiandra GD", 12F);
            rbDescription.Location = new Point(20, 283);
            rbDescription.Name = "rbDescription";
            rbDescription.Size = new Size(579, 191);
            rbDescription.TabIndex = 1;
            rbDescription.Text = "";
            rbDescription.TextChanged += richTextBox1_TextChanged;
            // 
            // txtIngredientName
            // 
            txtIngredientName.Font = new Font("Maiandra GD", 12F);
            txtIngredientName.Location = new Point(20, 170);
            txtIngredientName.Name = "txtIngredientName";
            txtIngredientName.Size = new Size(579, 36);
            txtIngredientName.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Honeydew;
            panel6.BorderStyle = BorderStyle.Fixed3D;
            panel6.Controls.Add(btnUpdateIngre);
            panel6.Controls.Add(btnDeleteIngre);
            panel6.Controls.Add(btnAddIngre);
            panel6.Controls.Add(rbUnitInStock);
            panel6.Controls.Add(txtPrice);
            panel6.Controls.Add(txtIngredientName1);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(label5);
            panel6.Font = new Font("Maiandra GD", 12F);
            panel6.Location = new Point(10, 742);
            panel6.Name = "panel6";
            panel6.Size = new Size(617, 428);
            panel6.TabIndex = 9;
            panel6.Paint += panel6_Paint;
            // 
            // btnUpdateIngre
            // 
            btnUpdateIngre.BackColor = Color.SpringGreen;
            btnUpdateIngre.Font = new Font("Maiandra GD", 12F);
            btnUpdateIngre.Location = new Point(407, 310);
            btnUpdateIngre.Name = "btnUpdateIngre";
            btnUpdateIngre.Size = new Size(145, 104);
            btnUpdateIngre.TabIndex = 15;
            btnUpdateIngre.Text = "Cập nhật ";
            btnUpdateIngre.UseVisualStyleBackColor = false;
            btnUpdateIngre.Click += btnUpdateIngre_Click;
            // 
            // btnDeleteIngre
            // 
            btnDeleteIngre.BackColor = Color.SpringGreen;
            btnDeleteIngre.Font = new Font("Maiandra GD", 12F);
            btnDeleteIngre.Location = new Point(239, 310);
            btnDeleteIngre.Name = "btnDeleteIngre";
            btnDeleteIngre.Size = new Size(162, 104);
            btnDeleteIngre.TabIndex = 14;
            btnDeleteIngre.Text = "Xóa Nguyên Liệu";
            btnDeleteIngre.UseVisualStyleBackColor = false;
            btnDeleteIngre.Click += btnDeleteIngre_Click;
            // 
            // btnAddIngre
            // 
            btnAddIngre.BackColor = Color.SpringGreen;
            btnAddIngre.Font = new Font("Maiandra GD", 12F);
            btnAddIngre.Location = new Point(69, 310);
            btnAddIngre.Name = "btnAddIngre";
            btnAddIngre.Size = new Size(161, 104);
            btnAddIngre.TabIndex = 10;
            btnAddIngre.Text = "Thêm Nguyên Liệu";
            btnAddIngre.UseVisualStyleBackColor = false;
            btnAddIngre.Click += btnAddIngre_Click;
            // 
            // rbUnitInStock
            // 
            rbUnitInStock.Font = new Font("Maiandra GD", 12F);
            rbUnitInStock.Location = new Point(189, 160);
            rbUnitInStock.Name = "rbUnitInStock";
            rbUnitInStock.Size = new Size(289, 134);
            rbUnitInStock.TabIndex = 10;
            rbUnitInStock.Text = "";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Maiandra GD", 12F);
            txtPrice.Location = new Point(189, 89);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(289, 36);
            txtPrice.TabIndex = 13;
            // 
            // txtIngredientName1
            // 
            txtIngredientName1.Font = new Font("Maiandra GD", 12F);
            txtIngredientName1.Location = new Point(189, 18);
            txtIngredientName1.Name = "txtIngredientName1";
            txtIngredientName1.Size = new Size(296, 36);
            txtIngredientName1.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Maiandra GD", 12F);
            label7.Location = new Point(69, 160);
            label7.Name = "label7";
            label7.Size = new Size(102, 29);
            label7.TabIndex = 12;
            label7.Text = "Số lượng";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Maiandra GD", 12F);
            label6.Location = new Point(122, 92);
            label6.Name = "label6";
            label6.Size = new Size(49, 29);
            label6.TabIndex = 11;
            label6.Text = "Gía";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Maiandra GD", 12F);
            label5.Location = new Point(30, 21);
            label5.Name = "label5";
            label5.Size = new Size(153, 29);
            label5.TabIndex = 10;
            label5.Text = "Nguyên Liệu:";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ControlLightLight;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(btnDetail);
            panel3.Controls.Add(panel4);
            panel3.Controls.Add(listView1);
            panel3.Controls.Add(btnLarge);
            panel3.Location = new Point(633, 11);
            panel3.Name = "panel3";
            panel3.Size = new Size(1423, 1159);
            panel3.TabIndex = 2;
            panel3.Paint += panel3_Paint_1;
            // 
            // panel2
            // 
            panel2.Controls.Add(treeView1);
            panel2.Location = new Point(1084, 125);
            panel2.Name = "panel2";
            panel2.Size = new Size(348, 1031);
            panel2.TabIndex = 3;
            // 
            // treeView1
            // 
            treeView1.Font = new Font("Malgun Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            treeView1.Location = new Point(3, 3);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(339, 1025);
            treeView1.TabIndex = 0;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // btnDetail
            // 
            btnDetail.BackColor = Color.PaleGreen;
            btnDetail.Font = new Font("Maiandra GD", 12F);
            btnDetail.Location = new Point(160, 1006);
            btnDetail.Name = "btnDetail";
            btnDetail.Size = new Size(148, 130);
            btnDetail.TabIndex = 3;
            btnDetail.Text = "Xem chi tiết";
            btnDetail.UseVisualStyleBackColor = false;
            btnDetail.Click += btnDetail_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.LightGreen;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(label1);
            panel4.Location = new Point(15, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(1411, 110);
            panel4.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Maiandra GD", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(461, 10);
            label1.Name = "label1";
            label1.Size = new Size(703, 86);
            label1.TabIndex = 5;
            label1.Text = "Quản lý nguyên liệu";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { IngredientName, Price, UnitInStock });
            listView1.Font = new Font("Maiandra GD", 12F);
            listView1.LargeImageList = imageList1;
            listView1.Location = new Point(15, 125);
            listView1.Name = "listView1";
            listView1.Size = new Size(1063, 875);
            listView1.SmallImageList = imageList3;
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // IngredientName
            // 
            IngredientName.Text = "IngredientName";
            IngredientName.Width = 350;
            // 
            // Price
            // 
            Price.Text = "Price";
            Price.Width = 150;
            // 
            // UnitInStock
            // 
            UnitInStock.Text = "UnitInStock";
            UnitInStock.Width = 150;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "images.jpg");
            // 
            // imageList3
            // 
            imageList3.ColorDepth = ColorDepth.Depth32Bit;
            imageList3.ImageStream = (ImageListStreamer)resources.GetObject("imageList3.ImageStream");
            imageList3.TransparentColor = Color.Transparent;
            imageList3.Images.SetKeyName(0, "canh-dep-han-quoc-6.jpg");
            // 
            // btnLarge
            // 
            btnLarge.BackColor = Color.PaleGreen;
            btnLarge.Font = new Font("Maiandra GD", 12F);
            btnLarge.Location = new Point(15, 1006);
            btnLarge.Name = "btnLarge";
            btnLarge.Size = new Size(139, 130);
            btnLarge.TabIndex = 1;
            btnLarge.Text = "Large Icon";
            btnLarge.UseVisualStyleBackColor = false;
            btnLarge.Click += btnLarge_Click;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "thiet-ke-nha-hang-bbq-rakuen-16.jpg");
            // 
            // IngredientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2061, 1172);
            Controls.Add(panel1);
            Name = "IngredientForm";
            Text = "Incredient";
            Load += Incredient_Load;
            panel1.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TreeView treeView1;
        private Panel panel3;
        private Button btnAdd;
        private Button btnDetail;
        private Button btnLarge;
        private Label label1;
        private Panel panel4;
        private ListView listView1;
        private Panel panel2;
        private Panel panel6;
        private Panel panel5;
        private RichTextBox rbDescription;
        private TextBox txtIngredientName;
        private ComboBox cbIngredientType;
        private TextBox txtPrice;
        private TextBox txtIngredientName1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private RichTextBox rbUnitInStock;
        private Button btnUpdateIngre;
        private Button btnDeleteIngre;
        private Button btnAddIngre;
        private ImageList imageList1;
        private ImageList imageList2;
        private ColumnHeader IngredientName;
        private ColumnHeader Price;
        private ColumnHeader UnitInStock;
        private ImageList imageList3;
    }
}