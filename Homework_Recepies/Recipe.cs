using System;
using System.Collections.Generic;
using System.Text;

namespace Homework_Recepies
{
    public class Recipe
    {
        public string Name { get; set; }
        public string Category { get; set; }

        public Recipe(string name, string category)
        {
            Name = name;
            Category = category;
        }
    }
}
