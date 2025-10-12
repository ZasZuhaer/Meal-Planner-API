using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace API.Models
{
    public class MealWriterDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<int> FoodIds { get; set; }
    }
}