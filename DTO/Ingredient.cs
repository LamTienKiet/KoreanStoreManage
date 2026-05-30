using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace KoreaStore.DTO
{
    internal class Ingredient
    {
        public int IngredientID { get; set; }
        public string IngredientName { get; set; }

        public decimal? Price { get; set; }

        public int UnitInStock { get; set; }

        public int IngredientTypeID { get; set; }

        public byte[]? Picture { get; set; }
    }
}
