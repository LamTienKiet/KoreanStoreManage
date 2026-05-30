using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;

namespace KoreaStore.BUS
{
    internal class BillOrderService
    {
        private readonly BillOrderRepo _repo = new BillOrderRepo();

        // Save bill and return generated HoaDon id
        public int SaveBill(BillOrder bill, string userNow = null)
        {
            return _repo.Save(bill, userNow);
        }

        public int GetNextBillNumberForToday()
        {
            return _repo.GetNextBillNumberForToday();
        }
    }
}

