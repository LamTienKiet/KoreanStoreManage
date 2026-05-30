using KoreaStore.DTO;
using Dapper;
using System.Collections.Generic;
using System.Linq;

namespace KoreaStore.DAO
{
    internal class AccountRepository : Connection
    {
        public List<Account> GetAll()
        {
            using (var connection = GetConnection())
            {
                string sql = @"
                    SELECT A.AccountID, A.MaNV, A.Username, A.Password, A.Status, A.Role,
                           E.HoTen
                    FROM Account A
                    JOIN Employee E ON A.MaNV = E.MaNV";

                return connection.Query<Account>(sql).ToList();
            }
        }

        public int AddTaiKhoan(Account ac)
        {
            using (var connection = GetConnection())
            {
                string sql = @"
                    INSERT INTO Account (MaNV, Username, Password, Status, Role)
                    VALUES (@MaNV, @Username, @Password, @Status, @Role)";

                return connection.Execute(sql, ac);
            }
        }

        public int UpdateRoleStatus(Account ac)
        {
            using (var connection = GetConnection())
            {
                string sql = @"
                    UPDATE Account
                    SET Role = @Role,
                        Status = @Status
                    WHERE AccountID = @AccountID";

                return connection.Execute(sql, ac);
            }
        }

        public Account GetByUsername(string username)
        {
            using (var connection = GetConnection())
            {
                string sql = "SELECT * FROM Account WHERE Username = @username";
                return connection.QueryFirstOrDefault<Account>(sql, new { username });
            }
        }
    }
}
