using API.Models;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Services.Description;

namespace API.Controllers
{
    [RoutePrefix("api/bmr")]
    public class BMRController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var message = BmrBmiService.BmrBmiGet();
            return Request.CreateResponse(HttpStatusCode.OK, message);
        }


        [HttpGet]
        [Route("calculate")]
        public HttpResponseMessage Calculate(BMRDTO bmrValues)
        {
            if(bmrValues == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new
                {
                    message = "Input values are required"
                });
            }

            double heightCm = bmrValues.HeightFeet * 30.48 + bmrValues.HeightInches * 2.54;
            double bmr = BMRService.CalculateBMR(bmrValues.WeightKg, heightCm, bmrValues.Age, bmrValues.Gender);
            double tdee = BMRService.CalculateTDEE(bmr, bmrValues.ActivityLevel);

            var result = new
            {
                BMR = bmr,
                TDEE = tdee,
                Category = "Click the url below to calculate your bmi and find out your body category",
                URL = "/api/bmi/calculate/" + (int)tdee
            };

            return Request.CreateResponse(HttpStatusCode.OK, result);

        }
    }
}
