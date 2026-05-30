using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DTO;
using KoreaStore.DAO;

namespace KoreaStore.BUS
{
    internal class IngreTypeService
    {
        IngreTypeRepo repo;

        public IngreTypeService()
        {
            repo = new IngreTypeRepo();
        }
        public List<IngredientType> GetIngredientTypes()
        {
            return repo.getAll();
        }

        public void AddIngreType(IngredientType type)
        {
            repo.Add(type);
        }

        public void UpdateIngreType(IngredientType type) 
        {
            repo.Update(type);        
        }

        public void DeleteIngredientType(int ingreTypeID) 
        {
            repo.Delete(ingreTypeID);
        }
    }
}
