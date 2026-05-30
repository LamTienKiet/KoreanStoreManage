using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KoreaStore.DAO;
using KoreaStore.DTO;

namespace KoreaStore.BUS
{
    internal class IngreService
    {
        IngreRepo repo;
        public IngreService()
        {
            repo = new IngreRepo();
        }

        public List<Ingredient> GetAllIngredientsById(int ingreID)
        {
            return repo.getAllByIngreTypeID(ingreID);
        }

        public List <Ingredient> GetAll() 
        { 
            return repo.getAll(); 
        }

        public void AddIngre(Ingredient ingre)
        {
            repo.AddIngredient(ingre);
        }

        public void DeleteIngre(int ingreID)
        {
            repo.DeleteIngredient(ingreID);
        }

        public void UpdateIngre(Ingredient ingre)
        {
            repo.UpdateIngredient(ingre);
        }

        public bool CheckEnough(int ingredientId, int requiredQuantity)
        {
           int currentStock = repo.GetStock(ingredientId);
            return currentStock >= requiredQuantity;
        }

        public void Reduce(int ingredienId, int quantity)
        {
            repo.ReduceStock(ingredienId, quantity);
        }

        public int GetStock(int ingredientId)
        {
            return repo.GetStock(ingredientId);
        }
    }

    
    
}
