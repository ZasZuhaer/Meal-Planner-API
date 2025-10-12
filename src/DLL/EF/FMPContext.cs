using DLL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DLL.EF
{
    public class FMPContext : DbContext
    {
        public DbSet<Food> Foods { get; set; }
        public DbSet<Meal> Meals { get; set; }

        // public DbSet<MealPlan> MealPlans { get; set; }
    }
}
