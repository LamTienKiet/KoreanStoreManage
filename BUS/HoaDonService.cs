using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;

namespace KoreaStore.BUS
{
    internal class HoaDonService
    {
        private readonly HoaDonRepo _repo = new HoaDonRepo();

        public int SaveHoaDon(HoaDon hd)
        {
            return _repo.InsertHoaDon(hd);
        }
    }
}
