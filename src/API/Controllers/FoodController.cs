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
    [RoutePrefix("api/food")]
    public class FoodController : ApiController
    {
        // [EnableCors("*", "*", "*")]
        [HttpGet]
        [Route("all")]
        public HttpResponseMessage GetAll()
        {
            try
            {
                var data = FoodService.GetAllFoods();
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("{id}")]
        public HttpResponseMessage Get(int id)
        {
            try
            {
                var data = FoodService.GetFood(id);
                return Request.CreateResponse(HttpStatusCode.OK, data);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpGet]
        [Route("search")]
        public HttpResponseMessage Search(string name = null, double? calorie = null, string filter = null)
        {
            if ((calorie.HasValue && string.IsNullOrEmpty(filter)) || (!calorie.HasValue && !string.IsNullOrEmpty(filter)))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Please provide both 'calorie' and 'filter' (greater, less, or equal) together");
            }
            if(!calorie.HasValue && string.IsNullOrEmpty(filter) && string.IsNullOrEmpty(name))
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Please provide search values");
            }
            try
            {
                var result = FoodService.SearchFood(name, calorie, filter);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
            }

        }


        [HttpPost]
        [Route("add")]
        public HttpResponseMessage Add(FoodDTO food)
        {
            var data = FoodService.AddFood(food);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpPut]
        [Route("edit")]
        public HttpResponseMessage Edit(FoodDTO food)
        {
            var data = FoodService.UpdateFood(food);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

        [HttpDelete]
        [Route("{id}")]
        public HttpResponseMessage Delete(int id)
        {
            var data = FoodService.DeleteFood(id);
            return Request.CreateResponse(HttpStatusCode.OK, data);
        }

    }
}
