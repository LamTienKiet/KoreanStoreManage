namespace KoreaStore
{
    partial class ProductItem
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
            picFood = new PictureBox();
            lblName = new Label();
            lblPrice = new Label();
            lblPiece = new Label();
            ((System.ComponentModel.ISupportInitialize)picFood).BeginInit();
            SuspendLayout();
            // 
            // picFood
            // 
            picFood.Location = new Point(3, 0);
            picFood.Name = "picFood";
            picFood.Size = new Size(186, 167);
            picFood.SizeMode = PictureBoxSizeMode.StretchImage;
            picFood.TabIndex = 0;
            picFood.TabStop = false;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Maiandra GD", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(3, 180);
            lblName.Name = "lblName";
            lblName.Size = new Size(59, 24);
            lblName.TabIndex = 1;
            lblName.Text = "label1";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Maiandra GD", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.ForeColor = Color.IndianRed;
            lblPrice.Location = new Point(135, 206);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(68, 24);
            lblPrice.TabIndex = 2;
            lblPrice.Text = "label2";
            // 
            // lblPiece
            // 
            lblPiece.AutoSize = true;
            lblPiece.Font = new Font("Maiandra GD", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPiece.Location = new Point(195, 10);
            lblPiece.Name = "lblPiece";
            lblPiece.Size = new Size(42, 21);
            lblPiece.TabIndex = 3;
            lblPiece.Text = "Suất";
            // 
            // ProductItem
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(lblPiece);
            Controls.Add(lblPrice);
            Controls.Add(lblName);
            Controls.Add(picFood);
            Name = "ProductItem";
            Size = new Size(246, 239);
            Load += ProductItem_Load;
            Click += ProductItem_Click;
            ((System.ComponentModel.ISupportInitialize)picFood).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picFood;
        private Label lblName;
        private Label lblPrice;
        private Label lblPiece;
    }
}
