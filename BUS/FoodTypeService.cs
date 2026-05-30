using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;

namespace KoreaStore.BUS
{
    internal class FoodTypeService
    {
        FoodTypeRepo repository;

        public FoodTypeService()
        {
            repository = new FoodTypeRepo();
        }

        public List<FoodType> GetLoaiMonAn()
        {
            return repository.getAll();
        }

        public void AddLoaiMonAn(FoodType loaiMon)
        {
            repository.Add(loaiMon);
        }

        public void UpdateLoaiMonAn(FoodType loaiMon)
        {
            repository.Update(loaiMon);
        }

        public void DeleteLoaiMonAn(string maLoai)
        {
            repository.Delete(maLoai);
        }
    }
}
