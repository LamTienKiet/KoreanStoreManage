using KoreaStore.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using KoreaStore.DAO;
using static KoreaStore.DAO.Connection;

namespace KoreaStore.BUS
{
    internal class EmployeeService
    {
        EmployeeRepo repository;
        public EmployeeService()
        {
            repository = new EmployeeRepo();
        }

        public List<Employee> GetAllNhanVien()
        {
            return repository.GetAll();
        }

        public void Add(Employee nv)
        {
            repository.AddNhanVien(nv);
        }

        public void Update(Employee nv)
        {
            repository.UpdateNhanVien(nv);
        }

        public void Save(Employee nv)
        {
            repository.SaveNhanVien(nv);
        }




    }
}
