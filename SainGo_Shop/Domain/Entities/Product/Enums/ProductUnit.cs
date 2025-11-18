using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.Product.Enums
{
    public enum ProductUnit
    {
        Kg,         // Kilogram - used for meat, vegetables, fruits (by weight)
        Gram,       // Gram - for small items like spices or snacks
        Piece,      // Piece - for individual items (e.g., chicken, cabbage)
        Bunch,      // Bunch - for leafy vegetables like water spinach
        Pack,       // Packaged items (snacks, dried food)
        Portion,    // Prepared meals, combos
        Bottle,     // Bottled liquids (e.g., fish sauce, cooking oil)
        Can,        // Canned food
        Box,        // Larger packaged goods (e.g., carton of milk)
        Item        // Generic for individual items like a watermelon or bread
    }
}
