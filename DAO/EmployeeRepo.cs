using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using KoreaStore.DTO;

namespace KoreaStore.DAO
{
    internal class EmployeeRepo : Connection
    {
        public List<Employee> GetAll()
        {
            using (var connection = GetConnection())
            {
                string sql = "SELECT * FROM Employee";
                return connection.Query<Employee>(sql).ToList();
            }
        }

        public int AddNhanVien(Employee nv)
        {
            using (var connection = GetConnection())
            {
                string sql = "INSERT INTO Employee (MaNV, HoTen, Sdt, Chucvu, CCCD, NgaySinh, GioiTinh, Salary) " +
                             "VALUES (@MaNV, @HoTen, @Sdt, @Chucvu, @CCCD, @NgaySinh, @GioiTinh, @Salary)";
                return connection.Execute(sql, nv);
            }
        }

        public int UpdateNhanVien(Employee nv)
        {
            using (var connection = GetConnection())
            {
                string sql = @"UPDATE Employee
                       SET HoTen   = @HoTen,
                           Sdt     = @Sdt,
                           Chucvu  = @Chucvu,
                           CCCD    = @CCCD,
                           NgaySinh = @NgaySinh,
                           GioiTinh = @GioiTinh,
                           Salary   = @Salary
                       WHERE MaNV = @MaNV";

                return connection.Execute(sql, nv);
            }
        }


        public int SaveNhanVien(Employee nv)
        {
            using (var connection = GetConnection())
            {
                string sqlCheck = "SELECT COUNT(1) FROM Employee WHERE MaNV = @MaNV";
                int count = connection.ExecuteScalar<int>(sqlCheck, new { nv.MaNV });
                if (count > 0)
                {
                    return UpdateNhanVien(nv);
                }
                else
                {
                    return AddNhanVien(nv);
                }
            }
        }

    }
}
