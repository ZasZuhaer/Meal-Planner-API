using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BmrBmiService
    {
        public static object BmrBmiGet()
        {
            var message = new
            {
                message_for_bmr = "Send a GET request to /api/bmr/calculate with this template to calculate BMR",
                message_for_bmi = "Send a GET request to /api/bmi/calculate with this template to calculate BMI",
                template = new
                {
                    Age = 22,
                    Gender = "male",
                    HeightFeet = 5,
                    HeightInches = 9,
                    WeightKg = 70,
                    ActivityLevel = 3
                },

                choosing_activity_level = new
                {
                    little_or_no_exercise = 1,
                    exercise_1to3_times_per_week = 2,
                    exercise_4to5_times_per_week = 3,
                    exercise_daily = 4,
                    intense_exercise_daily = 5,
                    very_intense_exercises = 6
                }

            };
            return message;
        }
    }
}
