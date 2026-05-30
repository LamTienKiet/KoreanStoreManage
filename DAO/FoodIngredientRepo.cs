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
    internal class FoodIngredientRepo
    {
        private readonly string _connectionString;

        public FoodIngredientRepo(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Lấy tất cả FoodIngredient
        public DataTable GetAll()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM FoodIngredient";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lấy danh sách nguyên liệu theo món ăn
        public List<FoodIngredient> GetByFood(string MaMon)
        {
            List<FoodIngredient> list = new List<FoodIngredient>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM FoodIngredient WHERE MaMon = @MaMon";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaMon", MaMon);

                conn.Open();
                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    list.Add(new FoodIngredient
                    {
                        FoodIngredientID = rd.IsDBNull(0) ? 0 : rd.GetInt32(0),
                        MaMon = rd.IsDBNull(1) ? string.Empty : rd.GetString(1),
                        IngredientID = rd.IsDBNull(2) ? 0 : rd.GetInt32(2),
                        // Use Convert.ToDecimal to safely handle DB types that may be int or decimal
                        Quantity = rd.IsDBNull(3) ? 0m : Convert.ToDecimal(rd["Quantity"])
                    });
                }
            }

            return list;
        }

        // Thêm
        public void Insert(FoodIngredient fi)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query =
                    @"INSERT INTO FoodIngredient (MaMon, IngredientId, Quantity)
                      VALUES (@m, @i, @q)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@m", fi.MaMon);
                cmd.Parameters.AddWithValue("@i", fi.IngredientID);
                cmd.Parameters.AddWithValue("@q", fi.Quantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Cập nhật
        public void Update(FoodIngredient fi)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query =
                    @"UPDATE FoodIngredient 
                      SET MaMon = @m, IngredientId = @i, Quantity = @q
                      WHERE FoodIngredientID = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", fi.FoodIngredientID);
                cmd.Parameters.AddWithValue("@m", fi.MaMon);
                cmd.Parameters.AddWithValue("@i", fi.IngredientID);
                cmd.Parameters.AddWithValue("@q", fi.Quantity);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Xóa
        public void Delete(int fiId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"DELETE FROM FoodIngredient WHERE FoodIngredientId = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", fiId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
    
}
