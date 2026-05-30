using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace KoreaStore.DAO
{
    internal class ThongKeRepo : Connection
    {
        // Trả về DataTable (dùng cho ListBox, Chart)
        private DataTable GetTable(string sql)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Trả về 1 giá trị duy nhất (SUM,…)
        private object ExecuteScalar(string sql)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    return cmd.ExecuteScalar();
                }
            }
        }

        //===============================
        // 1. TỔNG SỐ LƯỢNG MÓN BÁN RA
        //===============================
        public int GetTongSoLuongMon()
        {
            string sql = "SELECT ISNULL(SUM(SoLuong), 0) FROM ChiTietHoaDon";
            object result = ExecuteScalar(sql);
            if (result == null || result == DBNull.Value) return 0;
            return Convert.ToInt32(result);
        }

        //=======================================
        // 2. DOANH THU THEO NGÀY – TUẦN – THÁNG
        //=======================================
        public decimal GetDoanhThu(string type)
        {
            string sql;

            if (type == "DAY")
            {
                sql = @"SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon
                        WHERE CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)";
            }
            else if (type == "WEEK")
            {
                sql = @"SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon
                        WHERE DATEPART(WEEK, NgayLap) = DATEPART(WEEK, GETDATE())
                        AND DATEPART(YEAR, NgayLap) = DATEPART(YEAR, GETDATE())";
            }
            else // MONTH
            {
                sql = @"SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon
                        WHERE MONTH(NgayLap) = MONTH(GETDATE())
                        AND YEAR(NgayLap) = YEAR(GETDATE())";
            }

            object result = ExecuteScalar(sql);
            if (result == null || result == DBNull.Value) return 0m;
            return Convert.ToDecimal(result);
        }

        //=====================================
        // 3. TOP 5 MÓN BÁN CHẠY NHẤT
        //=====================================
        public DataTable GetTopMon()
        {
            string sql = @"
                SELECT TOP 5 
                    MaMon, 
                    ISNULL(SUM(SoLuong), 0) AS TongSL
                FROM ChiTietHoaDon
                GROUP BY MaMon
                ORDER BY TongSL DESC";

            return GetTable(sql);
        }

        //=====================================
        // 4. DỮ LIỆU CHO BIỂU ĐỒ DOANH THU
        //=====================================
        public DataTable GetDataChartDoanhThu(DateTime start, DateTime end, string groupBy)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = conn.CreateCommand())
            {
                conn.Open();

                string select;

                if (groupBy == "WEEK")
                {
                    select = @"
                        SELECT 
                            CONCAT(DATEPART(year, NgayLap), '-W', 
                                   RIGHT('0' + CAST(DATEPART(iso_week, NgayLap) AS VARCHAR(2)), 2)) AS Period,
                            ISNULL(SUM(TongTien), 0) AS DoanhThu
                        FROM HoaDon
                        WHERE CAST(NgayLap AS DATE) >= @start 
                          AND CAST(NgayLap AS DATE) <= @end
                        GROUP BY DATEPART(year, NgayLap), DATEPART(iso_week, NgayLap)
                        ORDER BY DATEPART(year, NgayLap), DATEPART(iso_week, NgayLap)";
                }
                else if (groupBy == "MONTH")
                {
                    select = @"
                        SELECT 
                            CONCAT(DATEPART(year, NgayLap), '-', 
                                   RIGHT('0' + CAST(MONTH(NgayLap) AS VARCHAR(2)), 2)) AS Period,
                            ISNULL(SUM(TongTien), 0) AS DoanhThu
                        FROM HoaDon
                        WHERE CAST(NgayLap AS DATE) >= @start 
                          AND CAST(NgayLap AS DATE) <= @end
                        GROUP BY DATEPART(year, NgayLap), MONTH(NgayLap)
                        ORDER BY DATEPART(year, NgayLap), MONTH(NgayLap)";
                }
                else // DAY
                    {
                        select = @"
            SELECT 
                FORMAT(NgayLap, 'yyyy-MM-dd') AS Period,
                ISNULL(SUM(TongTien), 0) AS DoanhThu
            FROM HoaDon
            WHERE CAST(NgayLap AS DATE) >= @start 
                AND CAST(NgayLap AS DATE) <= @end
            GROUP BY FORMAT(NgayLap, 'yyyy-MM-dd')
            ORDER BY FORMAT(NgayLap, 'yyyy-MM-dd')";
                    }

                cmd.CommandText = select;
                cmd.Parameters.AddWithValue("@start", start.Date);
                cmd.Parameters.AddWithValue("@end", end.Date);

                // DEBUG - Uncomment để xem query thực tế
                System.Diagnostics.Debug.WriteLine("=== THONGKE REPO DEBUG ===");
                System.Diagnostics.Debug.WriteLine($"GroupBy: {groupBy}");
                System.Diagnostics.Debug.WriteLine($"Start: {start.Date:yyyy-MM-dd}");
                System.Diagnostics.Debug.WriteLine($"End: {end.Date:yyyy-MM-dd}");
                System.Diagnostics.Debug.WriteLine($"Query: {select}");

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                // DEBUG - Uncomment để xem kết quả
                System.Diagnostics.Debug.WriteLine($"Rows returned: {dt.Rows.Count}");
                foreach (DataRow row in dt.Rows)
                {
                    System.Diagnostics.Debug.WriteLine($"  {row["Period"]} => {row["DoanhThu"]}");
                }

                return dt;
            }
        }

        //=====================================
        // 5. LẤY CHI TIẾT DOANH THU THEO NGÀY
        //=====================================
        public DataTable GetDoanhThuTheoNgay(DateTime date)
        {
            string sql = @"
                SELECT 
                    h.MaHoaDon,
                    h.NgayLap,
                    h.TongTien,
                    COUNT(ct.MaMon) AS SoMonKhacNhau,
                    SUM(ct.SoLuong) AS TongSoLuong
                FROM HoaDon h
                LEFT JOIN ChiTietHoaDon ct ON h.MaHoaDon = ct.MaHoaDon
                WHERE CAST(h.NgayLap AS DATE) = @date
                GROUP BY h.MaHoaDon, h.NgayLap, h.TongTien
                ORDER BY h.NgayLap DESC";

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@date", date.Date);

                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}