using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BMRService
    {
        public static double CalculateBMR(double weightKg, double heightCm, int age, string gender)
        {
            if (gender.ToLower() == "male")
            {
                return 10 * weightKg + 6.25 * heightCm - 5 * age + 5;
            }
            else
            {
                return 10 * weightKg + 6.25 * heightCm - 5 * age - 161;
            }
        }

        public static double CalculateTDEE(double bmr, int activity)
        {
            if (activity == 1)
            {
                return bmr * 1.2;
            }
            else if (activity == 2)
            {
                return bmr * 1.375;
            }
            else if (activity == 3)
            {
                return bmr * 1.55;
            }
            else if (activity == 4)
            {
                return bmr * 1.65;
            }
            else if (activity == 5)
            {
                return bmr * 1.75;
            }
            else if (activity == 6)
            {
                return bmr * 1.9;
            }
            return 0;
        }

    }

}
