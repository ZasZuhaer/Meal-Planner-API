namespace DLL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMealEntity : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Meals",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        MealCalories = c.Double(nullable: false),
                        MealProtein = c.Double(nullable: false),
                        MealCarbs = c.Double(nullable: false),
                        MealFat = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Foods", "Meal_Id", c => c.Int());
            CreateIndex("dbo.Foods", "Meal_Id");
            AddForeignKey("dbo.Foods", "Meal_Id", "dbo.Meals", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Foods", "Meal_Id", "dbo.Meals");
            DropIndex("dbo.Foods", new[] { "Meal_Id" });
            DropColumn("dbo.Foods", "Meal_Id");
            DropTable("dbo.Meals");
        }
    }
}
