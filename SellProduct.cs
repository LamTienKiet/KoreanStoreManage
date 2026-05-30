using KoreaStore.DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KoreaStore.DAO;
using KoreaStore.BUS;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace KoreaStore
{
    public partial class SellProduct : Form
    {
        private List<Food> allFoods = new List<Food>();
        IngreTypeService ingre = new IngreTypeService();
        IngreService ingreService = new IngreService();
        FoodIngredientService foodIngredientService = new FoodIngredientService();

        public SellProduct()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ManageProduct_Load(object sender, EventArgs e)
        {
            SetupGrid();
            SetupFlowLayout();
            LoadFoodsFromDatabase();

            btnNew.Visible = false;
            btnTienThua.Visible = false;
            lblTotal.Text = "0";
            dgvOrder.CellValueChanged += dataGridview_ValueChange;
            dgvOrder.CellEndEdit += dataGridview_EndEdit;
            SetBillNumberAndTime();

            btnStopAction.Visible = false;
        }

        private void SetupGrid()
        {
            dgvOrder.Columns.Add("SoTT", "Số TT");
            dgvOrder.Columns.Add("MaMon", "Mã món");
            dgvOrder.Columns.Add("TenMon", "Tên món");
            dgvOrder.Columns.Add("SoLuong", "Số lượng");
            dgvOrder.Columns.Add("Gia", "Giá");
            dgvOrder.Columns.Add("ThanhTien", "Thành tiền");

            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.MultiSelect = false;
            dgvOrder.AllowUserToAddRows = false;
        }

        private void SetBillNumberAndTime()
        {
            try
            {
                lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                int nextBillNumber = 1;

                using (SqlConnection conn = Connection.GetConnection())
                {
                    conn.Open();
                    string query = @"SELECT COUNT(*) FROM HoaDon 
                             WHERE CONVERT(date, NgayLap) = @today";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@today", today);
                        int countToday = (int)cmd.ExecuteScalar();
                        nextBillNumber = countToday + 1;
                    }
                }

                lblBill.Text = "Hóa đơn số: " + nextBillNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy số hóa đơn: " + ex.Message);
            }
        }

        private void SetupFlowLayout()
        {
            flowLayoutPanel1.FlowDirection = FlowDirection.LeftToRight;
            flowLayoutPanel1.WrapContents = true;
            flowLayoutPanel1.AutoScroll = true;
        }

        private void LoadFoodsFromDatabase()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();
                allFoods.Clear();

                // UI chỉ gọi BUS
                FoodService foodService = new FoodService();

                // BUS → DAO → DB
                allFoods = foodService.GetAll();

                // Hiển thị ra giao diện
                DisplayFoods(allFoods);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi tải danh sách món ăn:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void DisplayFoods(List<Food> foods)
        {
            flowLayoutPanel1.Controls.Clear();

            foreach (Food f in foods)
            {
                ProductItem card = new ProductItem();
                card.SetData(f);
                card.OnSelect = Item_OnSelect;
                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            pnlBot.BackColor = Color.LightCyan;
        }

        private int sttCounter = 1;

        public void Item_OnSelect(Food food)
        {
            if (food == null) return;

            // Nếu món đã tồn tại thì tăng số lượng
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["MaMon"].Value?.ToString() == food.MaMon)
                {
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value) + 1;
                    row.Cells["SoLuong"].Value = soLuong;
                    row.Cells["ThanhTien"].Value = soLuong * food.Gia;

                    // Tự động cập nhật tổng tiền khi thay đổi
                    UpdateTotalAmount();
                    return;
                }
            }

            // Nếu chưa có → thêm dòng mới
            dgvOrder.Rows.Add(
                dgvOrder.Rows.Count + 1,
                food.MaMon,
                food.TenMon,
                1,
                food.Gia,
                food.Gia
            );
            btnStopAction.Visible = true;

            // Tự động cập nhật tổng tiền
            UpdateTotalAmount();
        }

        // NÚT TÍNH TIỀN 
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào để tính tiền!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // CHỈ TÍNH TỔNG TIỀN - KHÔNG KIỂM TRA KHO
                decimal tongTien = 0;
                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    if (row.Cells["ThanhTien"].Value != null)
                    {
                        decimal thanhTien = 0;
                        decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out thanhTien);
                        tongTien += thanhTien;
                    }
                }

                txtTotal.Text = tongTien.ToString("N0");
                btnTienThua.Visible = true;

                MessageBox.Show(
                    $"Tổng tiền: {tongTien:N0} đ\n\nVui lòng nhập số tiền khách đưa và bấm 'Tiền thừa'.",
                    "Tính tiền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tính tiền:\n{ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            btnTienThua.Enabled = true;
        }

        private void txtMoney_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtChange_Leave(object sender, EventArgs e)
        {

        }

        // NÚT TIỀN THỪA 
        private void btnTienThua_Click(object sender, EventArgs e)
        {
            string totalText = txtTotal.Text.Replace(",", "").Replace(" đ", "").Replace("đ", "").Trim();
            if (!decimal.TryParse(totalText, out decimal total) || total <= 0)
            {
                MessageBox.Show("Vui lòng bấm 'Tính tiền' trước để tính tổng tiền!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMoney.Text, out decimal paid))
            {
                MessageBox.Show("Số tiền khách đưa không hợp lệ! Hãy nhập lại", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMoney.Clear();
                txtMoney.Focus();
                return;
            }

            if (paid < total)
            {
                decimal thieu = total - paid;
                MessageBox.Show($"Khách chưa đưa đủ tiền!\n\nCòn thiếu: {thieu:N0} đ", "Thiếu tiền",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtChange.Text = "0";
                txtMoney.Clear();
                txtMoney.Focus();
                return;
            }

            // Tính tiền thừa
            decimal change = paid - total;
            txtChange.Text = change.ToString("N0");

            MessageBox.Show(
                $"✓ Đã tính tiền thừa!\n\n" +
                $"Tổng tiền: {total:N0} đ\n" +
                $"Khách đưa: {paid:N0} đ\n" +
                $"Tiền thừa: {change:N0} đ\n\n" +
                $"Bấm 'Thanh toán' để hoàn tất và lưu hóa đơn.",
                "Tiền thừa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            btnTienThua.Enabled = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            dgvOrder.Rows.Clear();
            txtTotal.Clear();
            txtMoney.Clear();
            txtChange.Clear();
            lblTotal.Text = "0";

            SetBillNumberAndTime();
            btnNew.Visible = false;
            btnTienThua.Visible = false;
        }

        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào để in bill!");
                return;
            }

            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    decimal value = 0;
                    decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out value);
                    tongTien += value;
                }
            }

            txtTotal.Text = tongTien.ToString("N0");

            if (!decimal.TryParse(txtMoney.Text, out decimal tienKhachDua))
            {
                MessageBox.Show("Vui lòng nhập số tiền khách đưa!");
                return;
            }

            decimal tienThua = tienKhachDua - tongTien;

            if (tienThua < 0)
            {
                MessageBox.Show("Khách đưa chưa đủ tiền! Thiếu: " + Math.Abs(tienThua).ToString("N0") + "đ");
                txtChange.Text = "0";
                return;
            }

            txtChange.Text = tienThua.ToString("N0");

            StringBuilder bill = new StringBuilder();
            bill.AppendLine("====== HÓA ĐƠN THANH TOÁN ======");
            bill.AppendLine("Ngày: " + DateTime.Now);
            bill.AppendLine("--------------------------------");

            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                bill.AppendLine(
                    $"{row.Cells["TenMon"].Value}  x{row.Cells["SoLuong"].Value}  = {row.Cells["ThanhTien"].Value} đ");
            }

            bill.AppendLine("--------------------------------");
            bill.AppendLine("Tổng tiền: " + tongTien.ToString("N0") + " đ");
            bill.AppendLine("Tiền khách đưa: " + tienKhachDua.ToString("N0") + " đ");
            bill.AppendLine("--------------------------------");
            bill.AppendLine("Tiền thừa: " + tienThua.ToString("N0") + " đ");
            bill.AppendLine("================================");

            MessageBox.Show(bill.ToString(), "Hóa đơn");
        }

        // NÚT THANH TOÁN - TRỪ KHO + LƯU DB
        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món nào để thanh toán!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra đã tính tiền chưa
            if (string.IsNullOrWhiteSpace(txtTotal.Text) || txtTotal.Text == "0")
            {
                MessageBox.Show("Vui lòng bấm 'Tính tiền' trước!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra tiền khách đưa
            if (!decimal.TryParse(txtMoney.Text?.Replace(",", "").Replace(" đ", "").Trim(), out decimal tienKhachDua))
            {
                MessageBox.Show("Vui lòng nhập số tiền khách đưa!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal tongTien = 0;
            if (!decimal.TryParse(txtTotal.Text.Replace(",", "").Replace(" đ", "").Trim(), out tongTien))
            {
                MessageBox.Show("Lỗi tính tổng tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tienKhachDua < tongTien)
            {
                MessageBox.Show($"Khách chưa đưa đủ tiền! Thiếu {(tongTien - tienKhachDua):N0} đ",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // BƯỚC 1: KIỂM TRA TỒN KHO
                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    string maMon = row.Cells["MaMon"].Value.ToString();
                    int soLuongMon = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    string tenMon = row.Cells["TenMon"].Value.ToString();

                    var ingredients = foodIngredientService.GetIngredientParts(maMon);

                    if (ingredients.Count == 0)
                    {
                        MessageBox.Show($"Món '{tenMon}' chưa có công thức nguyên liệu!\nVui lòng cập nhật công thức trước.",
                            "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    foreach (var (ingredientId, quantityPer1) in ingredients)
                    {
                        decimal soLuongCanDung = quantityPer1 * soLuongMon;

                        if (!ingreService.CheckEnough(ingredientId, (int)soLuongCanDung))
                        {
                            int currentStock = ingreService.GetStock(ingredientId);
                            string ingredientName = GetIngredientName(ingredientId);

                            MessageBox.Show(
                                $"Món '{tenMon}' không đủ nguyên liệu!\n\n" +
                                $"Nguyên liệu: {ingredientName}\n" +
                                $"Cần: {soLuongCanDung}\n" +
                                $"Còn: {currentStock}",
                                "Thiếu nguyên liệu",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                // BƯỚC 2: TRỪ KHO NGUYÊN LIỆU
                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    string maMon = row.Cells["MaMon"].Value.ToString();
                    int soLuongMon = Convert.ToInt32(row.Cells["SoLuong"].Value);

                    var ingredients = foodIngredientService.GetIngredientParts(maMon);

                    foreach (var (ingredientId, quantityPer1) in ingredients)
                    {
                        decimal soLuongCanDung = quantityPer1 * soLuongMon;
                        ingreService.Reduce(ingredientId, (int)soLuongCanDung);
                    }
                }

                // BƯỚC 3: LƯU HÓA ĐƠN VÀO DATABASE
                var bill = new KoreaStore.DTO.BillOrder
                {
                    NgayLap = DateTime.Now,
                    Details = new System.Collections.Generic.List<KoreaStore.DTO.BillOrderDetail>()
                };

                foreach (DataGridViewRow row in dgvOrder.Rows)
                {
                    string maMon = row.Cells["MaMon"].Value?.ToString() ?? string.Empty;
                    if (string.IsNullOrEmpty(maMon)) continue;

                    if (!int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out int soLuong))
                        soLuong = 1;

                    decimal donGia = 0m;
                    if (!decimal.TryParse(row.Cells["Gia"].Value?.ToString(), out donGia))
                        decimal.TryParse(row.Cells["Gia"].Value?.ToString()?.Replace(",", "").Replace(" đ", "").Trim(), out donGia);

                    decimal thanhTien = donGia * soLuong;
                    if (decimal.TryParse(row.Cells["ThanhTien"].Value?.ToString(), out decimal ttTmp))
                        thanhTien = ttTmp;

                    string tenMon = row.Cells["TenMon"].Value?.ToString() ?? string.Empty;
                    string maLoai = string.Empty;
                    var f = allFoods.FirstOrDefault(x => x.MaMon == maMon);
                    if (f != null)
                    {
                        tenMon = string.IsNullOrEmpty(f.TenMon) ? tenMon : f.TenMon;
                        maLoai = f.MaLoai ?? string.Empty;
                    }

                    if (string.IsNullOrEmpty(tenMon)) tenMon = "(unknown)";
                    if (string.IsNullOrEmpty(maLoai)) maLoai = "(none)";

                    bill.Details.Add(new KoreaStore.DTO.BillOrderDetail
                    {
                        MaMon = maMon,
                        TenMon = tenMon,
                        MaLoai = maLoai,
                        SoLuong = soLuong,
                        DonGia = donGia,
                        ThanhTien = thanhTien
                    });
                }

                bill.TongTien = tongTien;
                bill.TienKhachDua = tienKhachDua;
                bill.TienThua = tienKhachDua - bill.TongTien;

                var svc = new KoreaStore.BUS.BillOrderService();
                string currentUser = Environment.UserName;
                int id = svc.SaveBill(bill, currentUser);

                if (id > 0)
                {
                    MessageBox.Show(
                        $"✓ Thanh toán thành công!\n\n" +
                        $"Hóa đơn số: {id}\n" +
                        $"Tổng tiền: {tongTien:N0} đ\n" +
                        $"Khách đưa: {tienKhachDua:N0} đ\n" +
                        $"Tiền thừa: {bill.TienThua:N0} đ\n\n" +
                        $"Kho đã được cập nhật!",
                        "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Reset form
                    dgvOrder.Rows.Clear();
                    txtTotal.Clear();
                    txtMoney.Clear();
                    txtChange.Clear();
                    btnTienThua.Visible = false;
                    btnStopAction.Visible = false;
                    btnNew.Visible = true;

                    // Cập nhật số hóa đơn mới
                    SetBillNumberAndTime();
                }
                else
                {
                    MessageBox.Show("Lưu hóa đơn không thành công.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            DisplayFoods(allFoods);
        }

        private void btnRice_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L01").ToList();
            DisplayFoods(filtered);
        }

        private void btnNoodle_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L02").ToList();
            DisplayFoods(filtered);
        }

        private void btnSoup_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L03").ToList();
            DisplayFoods(filtered);
        }

        private void btnHotPot_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L04").ToList();
            DisplayFoods(filtered);
        }

        private void btnChicken_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L11").ToList();
            DisplayFoods(filtered);
        }

        private void btnGrilled_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L05").ToList();
            DisplayFoods(filtered);
        }

        private void btnSnack_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L06").ToList();
            DisplayFoods(filtered);
        }

        private void btnDrink_Click(object sender, EventArgs e)
        {
            var filtered = allFoods.Where(f => f.MaLoai == "L07").ToList();
            DisplayFoods(filtered);
        }

        private string GetIngredientName(int ingredientId)
        {
            try
            {
                var allIngredients = ingreService.GetAll();
                var ingre = allIngredients.FirstOrDefault(i => i.IngredientID == ingredientId);
                return ingre?.IngredientName ?? $"Nguyên liệu #{ingredientId}";
            }
            catch
            {
                return $"Nguyên liệu #{ingredientId}";
            }
        }

        private void dataGridview_ValueChange(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvOrder.Columns["SoLuong"].Index)
            {
                UpdateRowTotal(e.RowIndex);
            }
        }

        private void dataGridview_EndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvOrder.Columns["SoLuong"].Index)
            {
                UpdateRowTotal(e.RowIndex);
            }
        }

        private void UpdateRowTotal(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvOrder.Rows.Count)
                return;

            var row = dgvOrder.Rows[rowIndex];

            if (!int.TryParse(row.Cells["SoLuong"].Value?.ToString(), out int soLuong))
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                row.Cells["SoLuong"].Value = 1;
                return;
            }

            if (soLuong <= 0)
            {
                var maMon = row.Cells["MaMon"].Value?.ToString();

                this.BeginInvoke(new Action(() =>
                {
                    if (string.IsNullOrEmpty(maMon))
                        return;

                    for (int i = 0; i < dgvOrder.Rows.Count; i++)
                    {
                        if (dgvOrder.Rows[i].Cells["MaMon"].Value?.ToString() == maMon)
                        {
                            dgvOrder.Rows.RemoveAt(i);
                            break;
                        }
                    }

                    for (int i = 0; i < dgvOrder.Rows.Count; i++)
                    {
                        dgvOrder.Rows[i].Cells["SoTT"].Value = i + 1;
                    }

                    // Cập nhật tổng tiền sau khi xóa
                    UpdateTotalAmount();
                }));

                return;
            }

            if (decimal.TryParse(row.Cells["Gia"].Value.ToString(), out decimal gia))
            {
                row.Cells["ThanhTien"].Value = (gia * soLuong).ToString();
            }

            for (int i = 0; i < dgvOrder.Rows.Count; i++)
            {
                dgvOrder.Rows[i].Cells["SoTT"].Value = i + 1;
            }

            // Tự động cập nhật tổng tiền khi thay đổi số lượng
            UpdateTotalAmount();
        }

        // Hàm tự động cập nhật tổng tiền
        private void UpdateTotalAmount()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null)
                {
                    decimal thanhTien = 0;
                    decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out thanhTien);
                    tongTien += thanhTien;
                }
            }

            lblTotal.Text = tongTien.ToString("N0");
        }

        private void btnChangeTable_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("Không có món để in!");
                return;
            }

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "PDF File|*.pdf";
            save.FileName = "HoaDon_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Tạo FileStream với using để tự động đóng
                    using (FileStream fs = new FileStream(save.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        // Tạo Document
                        iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A5);

                        // Gắn writer
                        PdfWriter.GetInstance(doc, fs);

                        doc.Open();

                        // --- Font Unicode ---
                        string fontPath = Path.Combine(Application.StartupPath, "fonts", "tahoma.ttf");
                        if (!File.Exists(fontPath))
                        {
                            MessageBox.Show("Không tìm thấy file font Tahoma tại: " + fontPath);
                            return;
                        }
                        BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font font = new iTextSharp.text.Font(bf, 12);

                        // --- Nội dung hóa đơn ---
                        doc.Add(new iTextSharp.text.Paragraph("====== NHÀ HÀNG SEOUL SOUL=======", font));
                        doc.Add(new iTextSharp.text.Paragraph("====== HÓA ĐƠN THANH TOÁN ======", font));
                        doc.Add(new iTextSharp.text.Paragraph($"Ngày: {DateTime.Now}", font));
                        doc.Add(new iTextSharp.text.Paragraph("--------------------------------", font));

                        foreach (DataGridViewRow row in dgvOrder.Rows)
                        {
                            string line = $"{row.Cells["TenMon"].Value}  x{row.Cells["SoLuong"].Value} = {row.Cells["ThanhTien"].Value} đ";
                            doc.Add(new iTextSharp.text.Paragraph(line, font));
                        }

                        doc.Add(new iTextSharp.text.Paragraph("--------------------------------", font));
                        doc.Add(new iTextSharp.text.Paragraph("Tổng tiền: " + txtTotal.Text + " đ", font));
                        doc.Add(new iTextSharp.text.Paragraph("Khách đưa: " + txtMoney.Text + " đ", font));
                        doc.Add(new iTextSharp.text.Paragraph("--------------------------------", font));
                        doc.Add(new iTextSharp.text.Paragraph("Tiền thừa: " + txtChange.Text + " đ", font));
                        doc.Add(new iTextSharp.text.Paragraph("================================", font));

                        doc.Close();
                    }

                    MessageBox.Show("Đã xuất file PDF thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file PDF:\n" + ex.Message);
                }
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string keyword = txtFind.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu không nhập gì → hiển thị tất cả món
                DisplayFoods(allFoods);
                return;
            }

            // Lọc danh sách món theo tên (không phân biệt hoa thường)
            var filtered = allFoods
                .Where(f => f.TenMon.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            if (filtered.Count == 0)
            {
                MessageBox.Show("Không tìm thấy món nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DisplayFoods(filtered);
        }

        private void btnStopAction_Click(object sender, EventArgs e)
        {
            dgvOrder.Rows.Clear();
            txtMoney.Clear();
            txtTotal.Clear();
            txtChange.Clear();
            lblTotal.Text = "0";
            btnTienThua.Visible = false;
            btnStopAction.Visible = false;
        }

        private void cbDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
                
        }


    }
}
