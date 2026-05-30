using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using KoreaStore.BUS;
using KoreaStore.DTO;


namespace KoreaStore.DAO
{
    internal class IngreTypeRepo : Connection
    {
        public List<IngredientType> getAll()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                string sql = "SELECT IngredientTypeID, IngredientTypeName, Description, Image FROM IngredientType";
                List<IngredientType> list = new List<IngredientType>();
                list = connection.Query<IngredientType>(sql).ToList();
                return list;
            }
        }

        public void Add(IngredientType ingredientType)
        {
            using (var connection = GetConnection())
            {
                string sql = "INSERT INTO IngredientType (IngredientTypeName, Description, Image) VALUES (@IngredientTypeName, @Description, @Image)";
                connection.Execute(sql, ingredientType);
            }
        }

        public void Update(IngredientType ingredientType)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                var sql = "UPDATE IngredientType SET IngredientTypeName=@IngredientTypeName, Description=@Description, Image=@Image WHERE IngredientTypeID=@IngredientTypeID";

                connection.Execute(sql, ingredientType);

            }
        }

        public void Delete(int ingredientTypeId)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                var sql = "DELETE FROM IngredientType WHERE IngredientTypeID=@IngredientTypeID";
                connection.Execute(sql, new { IngredientTypeID = ingredientTypeId });
            }
        }
    }
}