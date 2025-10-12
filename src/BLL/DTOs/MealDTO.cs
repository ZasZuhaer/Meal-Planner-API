using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs
{
    public class MealDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<FoodDTO> Foods { get; set; }

        public double MealCalories { get; set; }
        public double MealProtein { get; set; }
        public double MealCarbs { get; set; }
        public double MealFat { get; set; }

        public MealDTO()
        {
            Foods = new List<FoodDTO>();
        }
    }
}
