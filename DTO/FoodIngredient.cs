using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace KoreaStore.DAO
{
    internal class FoodIngredient
    {
        public int FoodIngredientID { get; set; }
        public string MaMon { get; set; }
        public int IngredientID { get; set; }

        // Use decimal to represent quantities that come from DECIMAL/NUMERIC DB columns
        public decimal Quantity { get; set; }
    }
}
