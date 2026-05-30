using KoreaStore.BUS;
using KoreaStore.DTO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KoreaStore
{
    public partial class StatisticalForm : Form
    {
        private ThongKeService service = new ThongKeService();
        private DataTable _dtTop = new DataTable();
        private DataTable _dtChart = new DataTable();

        public StatisticalForm()
        {
            InitializeComponent();
        }

        private void StatisticalForm_Load(object sender, EventArgs e)
        {
            try
            {
                dtpEnd.Value = DateTime.Today;
                dtpStart.Value = DateTime.Today.AddDays(-6); // Lấy tròn 7 ngày bao gồm hôm nay

                // Giới hạn không cho chọn quá ngày hiện tại
                dtpEnd.MaxDate = DateTime.Today;
                dtpStart.MaxDate = DateTime.Today;
            }
            catch { }

            LoadThongKe();
        }
         
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void LoadThongKe()
        {
            // 1. Tổng số lượng món
            try { lblTotalQty.Text = service.LayTongSoLuongMon().ToString(); }
            catch { lblTotalQty.Text = "0"; }

            // 2. Doanh thu theo lựa chọn
            string type = GetSelectedType();
            decimal doanhThu = 0m;
            try { doanhThu = service.LayDoanhThuTheo(type); }
            catch { doanhThu = 0m; }
            lblTotalRevenue.Text = doanhThu.ToString("N0");

            // 3. Top món
            LoadTopMon();

            // 4. Biểu đồ doanh thu (bar)
            LoadChartDoanhThu();

        }

        private string GetSelectedType()
        {
            if (rbDay.Checked) return "DAY";
            if (rbWeek.Checked) return "WEEK";
            return "MONTH";
        }

        private void LoadTopMon()
        {
            listBoxTopMon.Items.Clear();

            try
            {
                _dtTop = service.LayTopMon() ?? new DataTable();
                chartTop.Series.Clear();
                var s = chartTop.Series.Add("Top");
                s.ChartType = SeriesChartType.Doughnut;
                s.IsValueShownAsLabel = true;

                foreach (DataRow r in _dtTop.Rows)
                {
                    string ma = r["MaMon"]?.ToString() ?? "";
                    int qty = r["TongSL"] == DBNull.Value ? 0 : Convert.ToInt32(r["TongSL"]);
                    s.Points.AddXY(ma, qty);
                    listBoxTopMon.Items.Add($"{ma} - {qty}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải Top món:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChartDoanhThu()
        {
            try
            {
                DateTime start = dtpStart.Value.Date;
                DateTime end = dtpEnd.Value.Date;

                if ((end - start).TotalDays > 7)
                {
                    MessageBox.Show("Chỉ được phép xem thống kê trong tối đa 7 ngày!");
                    dtpStart.Value = end.AddDays(-6);
                    return;
                }

                string group = GetSelectedType(); // "day", "week", hoặc "month"
                _dtChart = service.LayDuLieuBieuDo(start, end, group);

                formsPlot1.Plot.Clear();

                if (_dtChart == null || _dtChart.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để hiển thị!");
                    formsPlot1.Refresh();
                    return;
                }

                // Lấy dữ liệu từ DataTable
                List<string> periods = new List<string>();
                List<double> values = new List<double>();

                foreach (DataRow r in _dtChart.Rows)
                {
                    periods.Add(r["Period"].ToString());
                    values.Add(Convert.ToDouble(r["DoanhThu"]));
                }

                // Tạo labels dựa theo loại group
                List<string> labels = new List<string>();
                foreach (string period in periods)
                {
                    string label = "";

                    if (group.ToLower() == "day")
                    {
                        // Format: 2025-12-18 -> 18/12
                        if (DateTime.TryParse(period, out DateTime dt))
                            label = dt.ToString("dd/MM");
                        else
                            label = period;
                    }
                    else if (group.ToLower() == "week")
                    {
                        // Format: 2025-W51 -> Tuần 51
                        label = period.Contains("W") ? "W" + period.Split('W')[1] : period;
                    }
                    else if (group.ToLower() == "month")
                    {
                        // Format: 2025-12 -> Tháng 12
                        if (period.Contains("-"))
                        {
                            string[] parts = period.Split('-');
                            label = "T" + parts[1];
                        }
                        else
                            label = period;
                    }
                    else
                    {
                        label = period;
                    }

                    labels.Add(label);
                }

                // Tạo positions
                double[] positions = Enumerable.Range(0, values.Count).Select(i => (double)i).ToArray();
                double[] valuesArray = values.ToArray();

                // VẼ CỘT
                var barPlot = formsPlot1.Plot.Add.Bars(positions, valuesArray);
                barPlot.Color = ScottPlot.Color.FromHex("#7878FF");

                // Thêm labels trên cột
                for (int i = 0; i < valuesArray.Length; i++)
                {
                    if (valuesArray[i] > 0)
                    {
                        var txt = formsPlot1.Plot.Add.Text(
                            valuesArray[i].ToString("#,##0"),
                            positions[i],
                            valuesArray[i] + (valuesArray.Max() * 0.02)
                        );
                        txt.LabelFontSize = 10;
                    }
                }

                // ===== PHẦN NÀY LÀ QUAN TRỌNG - CẤU HÌNH LABELS CHO TRỤC X =====
                // Tạo Tick positions và labels cho trục X
                ScottPlot.Tick[] ticks = new ScottPlot.Tick[positions.Length];
                for (int i = 0; i < positions.Length; i++)
                {
                    ticks[i] = new ScottPlot.Tick(positions[i], labels[i]);
                }

                // Áp dụng manual ticks cho trục X
                formsPlot1.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);

                // Xoay labels 45 độ cho dễ đọc
                formsPlot1.Plot.Axes.Bottom.TickLabelStyle.Rotation = 45;
                formsPlot1.Plot.Axes.Bottom.TickLabelStyle.Alignment = ScottPlot.Alignment.MiddleLeft;
                // ================================================================

                // Cấu hình trục Y
                formsPlot1.Plot.Axes.Left.Label.Text = "Doanh thu (VNĐ)";

                // Tắt lưới dọc, giữ lưới ngang
                formsPlot1.Plot.Grid.XAxisStyle.IsVisible = false;
                formsPlot1.Plot.Grid.YAxisStyle.IsVisible = true;

                // Auto scale
                formsPlot1.Plot.Axes.AutoScale();

                // Set margin cho trục X để labels không bị cắt
                formsPlot1.Plot.Axes.Margins(bottom: 0.2);

                formsPlot1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            // TODO: Implement CSV export
        }

        private void listBoxTopMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO: Handle selection
        }
    }
}