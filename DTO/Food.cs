using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoreaStore.DTO
{
    public class Food
    {
        public string MaMon { get; set; } = string.Empty;
        public string TenMon { get; set; }
        public string MoTa { get; set; }
        public decimal? Gia { get; set; }
        public byte[] ImageData { get; set; }

        public string MaLoai { get; set; }

        

    }
}
