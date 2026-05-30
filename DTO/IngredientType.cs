using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KoreaStore.DTO
{
    internal class IngredientType
    {
        public int IngredientTypeID {  get; set; }
        
        public string IngredientTypeName { get; set; }

        public string Description { get; set; }

        public byte[]? Image { get; set; }
    }
}
