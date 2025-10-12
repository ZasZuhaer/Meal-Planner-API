using AutoMapper;
using BLL.DTOs;
using DLL;
using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class MealService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Food, FoodDTO>().ReverseMap();
                cfg.CreateMap<Meal, MealDTO>().ReverseMap();
            });

            return new Mapper(config);
        }
        public static List<MealDTO> GetAllMeals()
        {
            var data = DataAccessFactory.MealData().GetAll();
            return GetMapper().Map<List<MealDTO>>(data);
        }
        public static MealDTO GetMeal(int id) 
        {
            var data = DataAccessFactory.MealData().Get(id);
            return GetMapper().Map<MealDTO>(data);
        }
        public static List<MealDTO> SearchMeal(string name, double? calorie, string filter)
        {
            var data = DataAccessFactory.MealData().Search(name, calorie, filter);
            return GetMapper().Map<List<MealDTO>>(data);
        }
        public static bool AddMeal(MealDTO meal)
        {
            var data = GetMapper().Map<Meal>(meal);
            return DataAccessFactory.MealData().Insert(data);
        }
        public static bool UpdateMeal(MealDTO meal)
        {
            var data = GetMapper().Map<Meal>(meal);
            return DataAccessFactory.MealData().Update(data);
        }
        public static bool DeleteMeal(int id)
        {
            return DataAccessFactory.MealData().Delete(id);
        }
    }
}
