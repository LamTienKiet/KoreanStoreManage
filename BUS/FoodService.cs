using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;
using Dapper;
using Microsoft.Data.SqlClient;

namespace KoreaStore.BUS
{
    internal class FoodService
    {
        FoodRepo repository;

        public FoodService()
        {
            repository = new FoodRepo();
        }

        public List<Food> GetAll()
        {
            return repository.getAll();
        }

        public List<Food> GetMonAnByLoai(string maLoai)
        {
            return repository.getMonAnByLoai(maLoai);
        }

        public void AddMonAn(Food mon)
        {
            repository.AddMonAn(mon);
        }

        public void DeleteMonAn(string maMon)
        {
            repository.DeleteMonAn(maMon);
        }

        public void UpdateMonAn(Food mon)
        {
            repository.UpdateMonAn(mon);
        }


    }
}
