using AutoMapper;
using BLL.DTOs;
using DLL;
using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class FoodService
    {
        public static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg => {
                cfg.CreateMap<Food, FoodDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
        public static List<FoodDTO> GetAllFoods()
        {
            var data = DataAccessFactory.FoodData().GetAll();
            return GetMapper().Map<List<FoodDTO>>(data);
        }

        public static FoodDTO GetFood(int id)
        {
            var data = DataAccessFactory.FoodData().Get(id);
            return GetMapper().Map<FoodDTO>(data);
        }

        public static List<FoodDTO> SearchFood(string name, double? calorie, string filter)
        {
            var data = DataAccessFactory.FoodData().Search(name, calorie, filter);
            return GetMapper().Map<List<FoodDTO>>(data);
        }

        public static bool AddFood(FoodDTO food)
        {
            var data = GetMapper().Map<Food>(food);
            return DataAccessFactory.FoodData().Insert(data);
        }

        public static bool UpdateFood(FoodDTO food)
        {
            var data = GetMapper().Map<Food>(food);
            return DataAccessFactory.FoodData().Update(data);
        }

        public static bool DeleteFood(int id)
        {
            return DataAccessFactory.FoodData().Delete(id);
        }

    }
}
