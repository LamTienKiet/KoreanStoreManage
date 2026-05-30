using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using KoreaStore.DTO;
using KoreaStore.DAO;

namespace KoreaStore.DAO
{
    internal class FoodTypeRepo : Connection
    {
        public List<FoodType> getAll()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = "SELECT MaLoai, TenLoai, MoTa FROM LoaiMonAn";
                List<FoodType> list = new List<FoodType>();
                list = connection.Query<FoodType>(sql).ToList();
                return list;
            }
        }

        public void Add(FoodType loaiMon)
        {
            using (var connection = GetConnection())
            {
                string sql = "INSERT INTO LoaiMonAn (MaLoai, TenLoai, MoTa) " +
                             "VALUES (@MaLoai, @TenLoai, @MoTa)";
                connection.Execute(sql, loaiMon);
            }
        }

        public void Update(FoodType loaiMon)
        {
            using (var connection = GetConnection())
            {
                string sql = "UPDATE LoaiMonAn SET TenLoai = @TenLoai, MoTa = @MoTa  " +
                             "WHERE MaLoai = @MaLoai";
                connection.Execute(sql, loaiMon);
            }
        }

        public void Delete(string maLoai)
        {
            using (var connection = GetConnection())
            {
                string sql = "DELETE FROM LoaiMonAn WHERE MaLoai = @MaLoai";
                connection.Execute(sql, new { MaLoai = maLoai });
            }
        }




    }


}
