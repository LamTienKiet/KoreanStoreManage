using KoreaStore.DAO;
using KoreaStore.DTO;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace KoreaStore.BUS
{
    internal class AccountService
    {
        private readonly AccountRepository _repo = new AccountRepository();

        public List<Account> GetAllTaiKhoan()
        {
            return _repo.GetAll();
        }

        // ✅ HASH TẠI BUS
        public int Add(Account ac)
        {
            ac.Password = HashPassword(ac.Password);
            return _repo.AddTaiKhoan(ac);
        }

        public int UpdateRoleStatus(Account ac)
        {
            return _repo.UpdateRoleStatus(ac);
        }

        public Account Login(string username, string password)
        {
            var acc = _repo.GetByUsername(username);
            if (acc == null) return null;

            string inputHash = HashPassword(password);
            if (acc.Password != inputHash) return null;

            return acc;
        }

        private string HashPassword(string pass)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(pass));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
    }
}
