using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DTO;

namespace KoreaStore.DAO
{
    internal class HoaDonRepo
    {
        /// <summary>
        /// Insert a HoaDon record and return generated identity id.
        /// </summary>
        public int InsertHoaDon(HoaDon hd)
        {
            if (hd == null) throw new ArgumentNullException(nameof(hd));

            using (SqlConnection conn = Connection.GetConnection())
            {
                conn.Open();

                string sql =
                    @"INSERT INTO HoaDon (NgayLap, TongTien, TienKhachDua, TienThua)
                      VALUES (@NgayLap, @TongTien, @TienKhachDua, @TienThua);
                      SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
                    cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
                    cmd.Parameters.AddWithValue("@TienKhachDua", hd.TienKhachDua);
                    cmd.Parameters.AddWithValue("@TienThua", hd.TienThua);

                    object result = cmd.ExecuteScalar();
                    return (result != null) ? Convert.ToInt32(result) : 0;
                }
            }
        }
    }
}
