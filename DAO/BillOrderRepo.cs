using KoreaStore.DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace KoreaStore.DAO
{
    internal class BillOrderRepo
    {
        /// <summary>
        /// Insert into HoaDon then insert each detail row into ChiTietHoaDon table.
        /// Matches schema:
        /// HoaDon: MaHoaDon (PK)
        /// ChiTietHoaDon: Id, HoaDonID (FK), MaMon, SoLuong, DonGia, ThanhTien
        /// </summary>
        public int Save(BillOrder bill, string userNow = null)
        {
            if (bill == null) throw new ArgumentNullException(nameof(bill));

            using (SqlConnection conn = Connection.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1) Insert HoaDon and get id
                        string insertHoaDonSql = @"
                            INSERT INTO HoaDon (NgayLap, TongTien, TienKhachDua, TienThua)
                            VALUES (@NgayLap, @TongTien, @TienKhachDua, @TienThua);
                            SELECT CAST(SCOPE_IDENTITY() AS int);";

                        int hoaDonId;
                        using (var cmd = new SqlCommand(insertHoaDonSql, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@NgayLap", bill.NgayLap);
                            cmd.Parameters.AddWithValue("@TongTien", bill.TongTien);
                            cmd.Parameters.AddWithValue("@TienKhachDua", bill.TienKhachDua);
                            cmd.Parameters.AddWithValue("@TienThua", bill.TienThua);

                            object o = cmd.ExecuteScalar();
                            hoaDonId = (o != null) ? Convert.ToInt32(o) : 0;
                        }

                        if (hoaDonId <= 0)
                            throw new Exception("Không lấy được ID của HoaDon sau khi insert.");

                        // 2) Insert details into ChiTietHoaDon (this is the correct table for details)
                        string insertDetailSql = @"
                            INSERT INTO ChiTietHoaDon (HoaDonID, MaMon, SoLuong, DonGia, ThanhTien)
                            VALUES (@HoaDonID, @MaMon, @SoLuong, @DonGia, @ThanhTien);
                        ";

                        foreach (var d in bill.Details)
                        {
                            using (var cmd = new SqlCommand(insertDetailSql, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@HoaDonID", hoaDonId);
                                cmd.Parameters.AddWithValue("@MaMon", string.IsNullOrEmpty(d.MaMon) ? (object)DBNull.Value : d.MaMon);
                                cmd.Parameters.AddWithValue("@SoLuong", d.SoLuong);

                                // DonGia is decimal(18,2) in DB
                                var pDonGia = cmd.Parameters.Add("@DonGia", SqlDbType.Decimal);
                                pDonGia.Precision = 18;
                                pDonGia.Scale = 2;
                                pDonGia.Value = d.DonGia;

                                var pThanhTien = cmd.Parameters.Add("@ThanhTien", SqlDbType.Decimal);
                                pThanhTien.Precision = 18;
                                pThanhTien.Scale = 2;
                                pThanhTien.Value = d.ThanhTien;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return hoaDonId;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { /* ignore rollback errors */ }
                        throw;
                    }
                }
            }
        }

        public int GetNextBillNumberForToday()
        {
            using (SqlConnection conn = Connection.GetConnection())
            {
                conn.Open();
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string query = @"SELECT COUNT(*) FROM HoaDon WHERE CONVERT(date, NgayLap) = @today";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@today", today);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count + 1;
                }
            }
        }
    }
}
