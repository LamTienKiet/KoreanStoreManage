using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using KoreaStore.DTO;
using Microsoft.Data.SqlClient;

namespace KoreaStore.DAO
{
    internal class IngreRepo : Connection
    {
        public List<Ingredient> getAll()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = "SELECT * FROM Ingredient";
                List<Ingredient> list = new List<Ingredient>();
                list = connection.Query<Ingredient>(sql).ToList();
                return list;
            }
        }

        public List<Ingredient> getAllByIngreTypeID(int IngredientTypeID)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = "SELECT IngredientID, IngredientName,Price, UnitInStock FROM Ingredient Where IngredientTypeID=@IngredientTypeID";
                List<Ingredient> list = new List<Ingredient>();
                list = connection.Query<Ingredient>(sql, new
                {
                    IngredientTypeID = IngredientTypeID
                }).ToList();
                return list;
            }

            return null;
        }

        public void AddIngredient(Ingredient ingredient)
        {
            using (SqlConnection connection = GetConnection())
            {
                string sql = @"INSERT INTO Ingredient (IngredientName, Price, UnitInStock,IngredientTypeID, Picture)
                       VALUES (@IngredientName, @Price, @UnitInStock, @IngredientTypeID, @Picture)";
                connection.Execute(sql, ingredient);
            }
        }

        public void DeleteIngredient(int ingredientId)
        {
            using (SqlConnection connection = GetConnection())
            {
                string sql = "DELETE FROM Ingredient WHERE IngredientID = @IngredientID";
                connection.Execute(sql, new { IngredientID = ingredientId });
            }
        }

        public void UpdateIngredient (Ingredient ingredient)
        {
            using (SqlConnection connection = GetConnection())
            {
                string sql = @"UPDATE Ingredient SET 
                       IngredientName = @IngredientName,
                       Price = @Price,
                       UnitInStock = @UnitInStock,
                       Picture = @Picture
                       WHERE IngredientID = @IngredientID";
                connection.Execute(sql, ingredient);
            }
        }

        public int GetStock(int ingredientId)
        {
            using (SqlConnection connection = GetConnection())
            {
                string sql = "SELECT UnitInStock FROM Ingredient WHERE IngredientID = @IngredientID";
                return connection.QuerySingleOrDefault<int>(sql, new { IngredientID = ingredientId });
            }
        }

        public void ReduceStock(int ingredientId, int quantity)
        {
            using (SqlConnection connection = GetConnection())
            {
                string sql = "UPDATE Ingredient SET UnitInStock = UnitInStock - @Quantity WHERE IngredientID = @IngredientID";
                connection.Execute(sql, new { Quantity = quantity, IngredientID = ingredientId });
            }
        }

    }
}
