using DLL.EF;
using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.Repos
{
    public class MealRepo : IRepo<Meal>
    {
        FMPContext db;
        public MealRepo()
        {
            db = new FMPContext();
        }
        public List<Meal> GetAll()
        {
            return db.Meals.Include("Foods").ToList();
        }
        public Meal Get(int id)
        {
            return db.Meals.Include("Foods").FirstOrDefault(meal => meal.Id == id);
        }
        public List<Meal> Search(string name, double? calorie, string filter)
        {
            var meals = (
                    from meal in db.Meals
                    where meal.Name.Contains(name)
                    select meal
                    ).ToList();
            return meals;
        }
        public bool Insert(Meal meal)
        {
            meal.MealCalories = meal.Foods.Sum(food => food.Calories);
            meal.MealProtein = meal.Foods.Sum(food => food.Protein);
            meal.MealCarbs = meal.Foods.Sum(food => food.Carbs);
            meal.MealFat = meal.Foods.Sum(food => food.Fat);

            db.Meals.Add(meal);
            return db.SaveChanges() > 0;
        }
        public bool Update(Meal meal)
        {
            var existingMeal = db.Meals.Find(meal.Id);
            existingMeal.Name = meal.Name;
            existingMeal.Foods.Clear();
            existingMeal.Foods = meal.Foods;
            existingMeal.MealCalories = meal.Foods.Sum(food => food.Calories);
            existingMeal.MealProtein = meal.Foods.Sum(food => food.Protein);
            existingMeal.MealCarbs = meal.Foods.Sum(food => food.Carbs);
            existingMeal.MealFat = meal.Foods.Sum(food => food.Fat);

            return db.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var meal = db.Meals.Find(id);
            db.Meals.Remove(meal);
            return db.SaveChanges() > 0;
        }
        public void Save()
        {
            db.SaveChanges();
        }
    }
}
