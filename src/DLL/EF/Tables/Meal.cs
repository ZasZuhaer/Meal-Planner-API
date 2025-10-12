using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.EF.Tables
{
    public class Meal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual List<Food> Foods { get; set; }
        public double MealCalories { get; set; }
        public double MealProtein { get; set; }
        public double MealCarbs { get; set; }
        public double MealFat { get; set; }
        public Meal()
        {
            Foods = new List<Food>();
        }
    }
}
