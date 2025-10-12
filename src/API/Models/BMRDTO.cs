using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace API.Models
{
    public class BMRDTO
    {
        public int Age { get; set; }
        public string Gender { get; set; } 
        public int HeightFeet { get; set; }
        public int HeightInches { get; set; }
        public double WeightKg { get; set; }
        public int ActivityLevel { get; set; } 
    }
}