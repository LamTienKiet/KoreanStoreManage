using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoreaStore.DTO
{
    internal class Account
    {
        public int AccountID { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Status { get; set; }
        public string Role { get; set; }
    }
}
