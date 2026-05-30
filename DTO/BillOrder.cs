using System;
using System.Collections.Generic;

namespace KoreaStore.DTO
{
    public class BillOrder
    {
        public int Id { get; set; }               // returned HoaDon id
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public decimal TongTien { get; set; }
        public decimal TienKhachDua { get; set; }
        public decimal TienThua { get; set; }

        public List<BillOrderDetail> Details { get; set; } = new List<BillOrderDetail>();
    }

    public class BillOrderDetail
    {
        public int Id { get; set; }
        public int HoaDonID { get; set; }         // will be filled by repo after insert HoaDon
        public string MaMon { get; set; } = string.Empty;
        public string TenMon { get; set; } = string.Empty; // required NOT NULL in BillOrder table
        public string MaLoai { get; set; } = string.Empty; // required NOT NULL in BillOrder table
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }    // computed in DB (optional) but keep here
    }
}


