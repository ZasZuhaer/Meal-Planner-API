using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class BMIService
    {
        public static double CalculateBMI(double weightKg, double heightM)
        {
            return weightKg / (heightM * heightM);
        }
        public static string BMICategory(double bmi)
        {
            if (bmi < 18.5) return "Underweight";
            if (bmi < 24.9) return "Normal weight";
            if (bmi < 29.9) return "Overweight";
            return "Obesity";
        }
    }
}
