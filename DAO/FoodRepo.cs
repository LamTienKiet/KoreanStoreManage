using Dapper;
using KoreaStore.DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoreaStore.DAO
{
    internal class FoodRepo : Connection
    {
        public List<Food> getAll()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = "SELECT MaMon, TenMon, MoTa, Gia, ImageData, MaLoai FROM MonAn";
                List<Food> list = new List<Food>();
                list = connection.Query<Food>(sql).ToList();
                return list;
            }
        }

        public List<Food> getMonAnByLoai(string maLoai)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = @"SELECT MaMon, TenMon, MoTa, Gia, ImageData, MaLoai
                           FROM MonAn WHERE MaLoai = @MaLoai";
                return connection.Query<Food>(sql, new { MaLoai = maLoai }).ToList();
            }
        }

        public void AddMonAn(Food mon)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                INSERT INTO MonAn (MaMon, TenMon, Gia, MaLoai, MoTa, ImageData)
                VALUES (@MaMon, @TenMon, @Gia, @MaLoai, @MoTa, @ImageData)";
                cmd.Parameters.AddWithValue("@MaMon", mon.MaMon ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@TenMon", mon.TenMon ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gia", mon.Gia ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaLoai", mon.MaLoai ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTa", mon.MoTa ?? (object)DBNull.Value);
                
                var imgParam = new SqlParameter("@ImageData", SqlDbType.VarBinary);
                imgParam.Value = (object)mon.ImageData ?? DBNull.Value;
                cmd.Parameters.Add(imgParam);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteMonAn(string maMon)
        {
            using SqlConnection conn = Connection.GetConnection();
            conn.Open();

            SqlTransaction tran = conn.BeginTransaction();

            try
            {
                SqlCommand cmd1 = new SqlCommand(
                    "DELETE FROM FoodIngredient WHERE MaMon = @MaMon",
                    conn, tran);
                cmd1.Parameters.AddWithValue("@MaMon", maMon);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand(
                    "DELETE FROM MonAn WHERE MaMon = @MaMon",
                    conn, tran);
                cmd2.Parameters.AddWithValue("@MaMon", maMon);
                cmd2.ExecuteNonQuery();

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void UpdateMonAn(Food mon)
        {
            using (var conn = GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                UPDATE MonAn
                SET TenMon = @TenMon,
                    Gia = @Gia,
                    MaLoai = @MaLoai,
                    MoTa = @MoTa,
                    
                    ImageData = @ImageData
                WHERE MaMon = @MaMon";
                cmd.Parameters.AddWithValue("@MaMon", mon.MaMon);
                cmd.Parameters.AddWithValue("@TenMon", mon.TenMon ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Gia", mon.Gia ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MaLoai", mon.MaLoai ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@MoTa", mon.MoTa ?? (object)DBNull.Value);
                
                var imgParam = new SqlParameter("@ImageData", SqlDbType.VarBinary);
                imgParam.Value = (object)mon.ImageData ?? DBNull.Value;
                cmd.Parameters.Add(imgParam);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

        }


    }
}
