using DLL.EF;
using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repos
{
    internal class FoodRepo : IRepo<Food>
    {
        FMPContext db;
        public FoodRepo()
        {
            db = new FMPContext();
        }
        public List<Food> GetAll()
        {
            var foods = (
                        from food in db.Foods
                        group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                        let a_food = grp.FirstOrDefault()
                        orderby a_food.Id
                        select a_food
                        ).ToList();

            return foods;
        }
        public Food Get(int id)
        {
            return db.Foods.Find(id);
        }
        public List<Food> Search(string name, double? calorie, string filter)
        {
            if (!string.IsNullOrEmpty(name) && !calorie.HasValue && string.IsNullOrEmpty(filter))
            {
                var foods = (
                        from food in db.Foods
                        group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                        let a_food = grp.FirstOrDefault()
                        where a_food.Name.Contains(name)
                        select a_food
                        ).ToList();
                return foods;
            }
            else if (string.IsNullOrEmpty(name) && calorie.HasValue && !string.IsNullOrEmpty(filter))
            {
                if (filter == "greater")
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories > calorie
                                select a_food
                                ).ToList();
                    return foods;
                }
                else if (filter == "less")
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories < calorie
                                select a_food
                                ).ToList();
                    return foods;
                }
                else
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories == calorie
                                select a_food
                                ).ToList();
                    return foods;
                }
            }
            else
            {
                if (filter == "greater")
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories > calorie && a_food.Name.Contains(name)
                                select a_food
                                ).ToList();
                    return foods;
                }
                else if (filter == "less")
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories < calorie && a_food.Name.Contains(name)
                                select a_food
                                ).ToList();
                    return foods;
                }
                else
                {
                    var foods = (
                                from food in db.Foods
                                group food by new { food.Name, food.Calories, food.Protein, food.Carbs, food.Fat } into grp
                                let a_food = grp.FirstOrDefault()
                                where a_food.Calories == calorie && a_food.Name.Contains(name)
                                select a_food
                                ).ToList();
                    return foods;
                }
            }
        }
        public bool Insert(Food food)
        {
            db.Foods.Add(food);
            return db.SaveChanges() > 0;
        }
        public bool Update(Food food)
        {
            var existingFood = db.Foods.Find(food.Id);
            db.Entry(existingFood).CurrentValues.SetValues(food);
            return db.SaveChanges() > 0;
            
        }
        public bool Delete(int id)
        {
            var food = db.Foods.Find(id);
            db.Foods.Remove(food);
            return db.SaveChanges() > 0;
        }
        public void Save()
        {
            db.SaveChanges();
        }
    }
}
