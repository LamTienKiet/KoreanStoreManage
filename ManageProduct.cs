using KoreaStore.BUS;
using KoreaStore.DAO;
using KoreaStore.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KoreaStore
{
    public partial class ManageProduct : Form
    {
        FoodService _foodService;
        FoodTypeService _foodTypeService;
        IngreService _ingreService;
        FoodIngredientService _foodIngreService;
        public ManageProduct()
        {

            _foodService = new FoodService();
            _foodTypeService = new FoodTypeService();
            _ingreService = new IngreService();
            _foodIngreService = new FoodIngredientService();

            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Add("MaMon", "Mã Món Ăn");
            dataGridView1.Columns.Add("TenMon", "Tên Món");
            dataGridView1.Columns.Add("Gia", "Gía");
            dataGridView1.Columns.Add("MaLoai", "Mã loại");
            dataGridView1.Columns.Add("MoTa", "Mô Tả");


            var imgCol = new DataGridViewImageColumn();
            imgCol.Name = "ImageData";
            imgCol.HeaderText = "Hình Ảnh";
            imgCol.DataPropertyName = "Image";
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            imgCol.Width = 120;
            dataGridView1.Columns.Add(imgCol);


            // Gắn DataPropertyName để bind dữ liệu từ database
            dataGridView1.Columns["MaMon"].DataPropertyName = "MaMon";
            dataGridView1.Columns["TenMon"].DataPropertyName = "TenMon";
            dataGridView1.Columns["Gia"].DataPropertyName = "Gia";
            dataGridView1.Columns["MaLoai"].DataPropertyName = "MaLoai";
            dataGridView1.Columns["MoTa"].DataPropertyName = "MoTa";

            dataGridView1.Columns["ImageData"].DataPropertyName = "ImageData";



            // (Tùy chọn) căn giữa, tự động giãn cột cho đẹp
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void ManageProduct_Load(object sender, EventArgs e)
        {
            LoadProducts();
            btnStopAction.Visible = false;
            cbTenMon.DataSource = _foodService.GetAll();
            cbTenMon.DisplayMember = "TenMon";
            cbTenMon.ValueMember = "MaMon";
            cbIngre.DataSource = _ingreService.GetAll();
            cbIngre.DisplayMember = "IngredientName";
            cbIngre.ValueMember = "IngredientID";
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        public void LoadProducts()
        {
            List<Food> products = _foodService.GetAll();
            // Chuyển đổi dữ liệu để hiển thị ảnh đúng cách
            var displayList = products.Select(p => new
            {

                p.MaMon,
                p.TenMon,
                p.Gia,
                p.MaLoai,
                p.MoTa,

                ImageData = ByteArrayToImage(p.ImageData) // Chuyển byte[] thành Image
            }).ToList();
            dataGridView1.DataSource = displayList;


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridview1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            txtMaMon.Text = row.Cells["MaMon"].Value?.ToString();
            txtTenMon.Text = row.Cells["TenMon"].Value?.ToString();
            txtGia.Text = row.Cells["Gia"].Value?.ToString();
            cbFoodType.Text = row.Cells["MaLoai"].Value?.ToString();
            txtDescription.Text = row.Cells["MoTa"].Value?.ToString();


            // Load ảnh
            if (row.Cells["ImageData"].Value != null)
                picFood.Image = (Image)row.Cells["ImageData"].Value;
            btnStopAction.Visible = true;

        }


        // Resize ảnh để grid không bị nặng
        private byte[] ResizeImageBytes(byte[] imageData, int width, int height)
        {
            using (var ms = new MemoryStream(imageData))
            {
                Image img = Image.FromStream(ms);
                Image newImg = new Bitmap(img, new Size(width, height));

                using (var ms2 = new MemoryStream())
                {
                    newImg.Save(ms2, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms2.ToArray();
                }
            }
        }

        // Convert ảnh → byte[]
        private byte[] ImageToByteArray(Image img)
        {
            // Save a detached copy to avoid issues if original img is tied to a stream/file
            using (var ms = new MemoryStream())
            {
                using (var copy = new Bitmap(img))
                {
                    copy.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }

        // Convert byte[] → Image

        private Image ByteArrayToImage(byte[] data)
        {
            if (data == null) return null;
            using (var ms = new MemoryStream(data))
            using (var tmp = Image.FromStream(ms))
            {
                return new Bitmap(tmp); // detached copy
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                // Open file stream, create image, then copy into an independent Bitmap before disposing the stream
                using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
                {
                    using (var temp = Image.FromStream(fs))
                    {
                        picFood.Image?.Dispose();
                        picFood.Image = new Bitmap(temp); // independent copy
                    }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Food food = new Food()
            {
                MaMon = txtMaMon.Text,
                TenMon = txtTenMon.Text,
                Gia = decimal.Parse(txtGia.Text),
                MaLoai = cbFoodType.Text, // ← use Text (or SelectedValue) not AllowDrop
                MoTa = txtDescription.Text,
                ImageData = picFood.Image != null ? ImageToByteArray(picFood.Image) : null
            };

            _foodService.AddMonAn(food);
            MessageBox.Show("Đã thêm món!");
            LoadProducts();
            ClearInput();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Hãy chọn món trước!");
                return;
            }

            _foodService.DeleteMonAn(txtMaMon.Text);
            MessageBox.Show("Đã xóa!");
            ClearInput();   
            LoadProducts();
            btnStopAction.Visible = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaMon.Text))
            {
                MessageBox.Show("Hãy chọn món trước!");
                return;
            }

            Food food = new Food()
            {
                MaMon = txtMaMon.Text,
                TenMon = txtTenMon.Text,
                Gia = decimal.Parse(txtGia.Text),
                MaLoai = cbFoodType.Text,
                MoTa = txtDescription.Text,

                ImageData = picFood.Image != null ? ImageToByteArray(picFood.Image) : null
            };

            _foodService.UpdateMonAn(food);
            MessageBox.Show("Đã cập nhật!");
            ClearInput();
            LoadProducts();
            btnStopAction.Visible = false;
        }

        public void ClearInput()
        {
            cbFoodType.SelectedIndex = -1;
            txtMaMon.Text = "";
            txtTenMon.Text = "";
            txtGia.Text = "";
            cbFoodType.Text = "";
            txtDescription.Text = "";
            picFood.Image = null;


        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string keyword = txtFind.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                LoadProducts();
                return;
            }


            // Retrieve all products and filter client-side to avoid changing repository layer.
            // Match against MaMon, TenMon, MaLoai, MoTa (case-insensitive)
            List<Food> allProducts = _foodService.GetAll();
            var results = allProducts.Where(p =>
                (!string.IsNullOrEmpty(p.MaMon) && p.MaMon.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(p.TenMon) && p.TenMon.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(p.MaLoai) && p.MaLoai.Contains(keyword, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrEmpty(p.MoTa) && p.MoTa.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả.");
            }

            var displayList = results.Select(p => new
            {
                p.MaMon,
                p.TenMon,
                p.Gia,
                p.MaLoai,
                p.MoTa,
                ImageData = ByteArrayToImage(p.ImageData)
            }).ToList();

            dataGridView1.DataSource = displayList;
        }

        private void btnStopAction_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            ClearInput();
        }

        private void btnAddIngre_Click(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Validate
                if (cbTenMon.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn món!");
                    return;
                }

                if (cbIngre.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn nguyên liệu!");
                    return;
                }

                if (!int.TryParse(txtSL.Text.Trim(), out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Số lượng nguyên liệu không hợp lệ!");
                    txtSL.Focus();
                    return;
                }

                string maMon = cbTenMon.SelectedValue.ToString();
                int ingredientId = Convert.ToInt32(cbIngre.SelectedValue);

                // 2️⃣ Tạo object FoodIngredient
                FoodIngredient fi = new FoodIngredient
                {
                    MaMon = maMon,
                    IngredientID = ingredientId,
                    Quantity = quantity
                };

                // 3️⃣ Insert DB
                _foodIngreService.Add(fi);

                MessageBox.Show("Đã thêm nguyên liệu cho món!", "Thành công");

                txtSL.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi thêm nguyên liệu:\n{ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }


}

