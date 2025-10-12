using API.Models;
using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
// using System.Web.Http.Cors;


namespace API.Controllers
{
    [RoutePrefix("api/meal")]
    public class MealController : ApiController
    {
        // [EnableCors("*", "*", "*")]
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            var data = MealService.GetAllMeals();
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            var data = MealService.GetMeal(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpGet]
        [Route("search")]
        public HttpResponseMessage Search(string name = null, double? calorie = null, string filter = null)
        {
            if ((calorie.HasValue && string.IsNullOrEmpty(filter)) || (!calorie.HasValue && !string.IsNullOrEmpty(filter)))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Please provide both 'calorie' and 'filter' (greater, less, or equal) together");
            }
            if (!calorie.HasValue && string.IsNullOrEmpty(filter) && string.IsNullOrEmpty(name))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Please provide search values");
            }
            var result = MealService.SearchMeal(name, calorie, filter);
            return Request.CreateResponse(HttpStatusCode.OK, result);

        }

        [HttpPost]
        [Route("add")]
        public HttpResponseMessage Add(MealWriterDTO mealWriter)
        {
            var foods = (
                        from id in mealWriter.FoodIds
                        let food = FoodService.GetFood(id)
                        where food != null
                        select food
                        ).ToList();

            var meal = new MealDTO();
            meal.Name = mealWriter.Name;
            meal.Foods = foods;
            
            var data = MealService.AddMeal(meal);
            return Request.CreateResponse(HttpStatusCode.OK, data);

        }

        [HttpPut]
        [Route("edit")]
        public HttpResponseMessage Edit(MealWriterDTO mealWriter)
        {
            var meal = MealService.GetMeal(mealWriter.Id);
            if(meal == null)
            {
                return Request.CreateResponse(HttpStatusCode.NotFound, "Data not found");
            }

            meal.Name = mealWriter.Name;

            var foods = (
                        from id in mealWriter.FoodIds
                        let food = FoodService.GetFood(id)
                        where food != null
                        select food
                        ).ToList();

            meal.Foods.Clear();
            meal.Foods = foods;

            var data = MealService.UpdateMeal(meal);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = MealService.DeleteMeal(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);

        }


    }
}
