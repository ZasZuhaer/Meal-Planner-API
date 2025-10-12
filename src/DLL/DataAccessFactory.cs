using DLL.EF.Tables;
using DLL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL
{
    public class DataAccessFactory
    {
        public static IRepo<Food> FoodData()
        {
            return new FoodRepo();
        }
        public static IRepo<Meal> MealData()
        {
            return new MealRepo();
        }
    }
}
