using KoreaStore.DAO;
using KoreaStore.DTO;
using System.Collections.Generic;
using System.Data;

namespace KoreaStore.BUS
{
    internal class FoodIngredientService
    {
        private readonly FoodIngredientRepo _repo;

        public FoodIngredientService(string connectionString)
        {
            _repo = new FoodIngredientRepo(connectionString);
        }

        public FoodIngredientService()
        {
            // Initialize repository using the project's Connection helper
            // (Connection.GetConnection() returns a SqlConnection with the right connection string)
            _repo = new FoodIngredientRepo(Connection.GetConnection().ConnectionString);
        }

        public DataTable GetAll()
        {
            return _repo.GetAll();
        }

        public List<FoodIngredient> GetByFood(string foodId)
        {
            return _repo.GetByFood(foodId);
        }

        public void Add(FoodIngredient fi)
        {
            _repo.Insert(fi);
        }

        public void Update(FoodIngredient fi)
        {
            _repo.Update(fi);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }


        public List<(int IngredientId, decimal Quantity)> GetIngredientParts(string maMon)
        {
            var list = _repo.GetByFood(maMon);
            List<(int, decimal)> result = new List<(int, decimal)>();

            foreach (var fi in list)
            {
                result.Add((fi.IngredientID, fi.Quantity));
            }

            return result;
        }
    }
}