using API.Models;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;

namespace API.Controllers
{
    [RoutePrefix("api/bmi")]
    public class BMIController : ApiController
    {
        [HttpGet]
        [Route("")]
        public HttpResponseMessage Get()
        {
            var message = BmrBmiService.BmrBmiGet();
            return Request.CreateResponse(HttpStatusCode.OK, message);
        }


        [HttpGet]
        [Route("calculate/{tdee?}")]
        public HttpResponseMessage Calculate(BMIDTO bmiValues, int? tdee = null)
        {
            if (bmiValues == null)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, new
                {
                    message = "Input values are required"
                });
            }

            double heightM = (bmiValues.HeightFeet * 30.48 + bmiValues.HeightInches * 2.54)/100;
            double bmi = BMIService.CalculateBMI(bmiValues.WeightKg, heightM);
            string category = BMIService.BMICategory(bmi);
            int requirement = 0;

            if (tdee != null)
            {
                if (category == "Underweight")
                {
                    requirement = (int)tdee + 500;
                }
                else if (category == "Normal weight")
                {
                    requirement = (int)tdee;
                }
                else if (category == "Overweight")
                {
                    requirement = (int)tdee - 500;
                }
                else if (category == "Obesity")
                {
                    requirement = (int)tdee - 700;
                }

                var result = new
                {
                    BMI = bmi,
                    TDEE = tdee,
                    Category = category,
                    Recommended_Daily_Calorie_Intake = requirement
                };

                return Request.CreateResponse(HttpStatusCode.OK, result);

            }

            else
            {
                var result = new
                {
                    BMI = bmi,
                    Category = category
                };
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
        }
    }
}
