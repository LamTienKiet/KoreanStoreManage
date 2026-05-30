using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoreaStore.DTO
{
    internal class Employee
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string Sdt { get; set; }
        public string Chucvu { get; set; }
        public string CCCD { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public decimal? Salary { get; set; }


    }
}
