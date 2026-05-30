using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;
using System.Data;

namespace KoreaStore.BUS
{
    internal class ThongKeService
    {
        private ThongKeRepo repo = new ThongKeRepo();

        public int LayTongSoLuongMon()
        {
            return repo.GetTongSoLuongMon();
        }

        public decimal LayDoanhThuTheo(string type)
        {
            return repo.GetDoanhThu(type);
        }

        public DataTable LayTopMon()
        {
            return repo.GetTopMon();
        }

        public DataTable LayDuLieuBieuDo(DateTime start, DateTime end, string groupBy)
        {
            return repo.GetDataChartDoanhThu(start, end, groupBy);
        }
    }
}
