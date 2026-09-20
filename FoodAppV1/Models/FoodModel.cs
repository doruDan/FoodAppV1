namespace FoodAppV1.Models
{
    public class FoodModel
    {
        public int FdcId { get; set; }
        public string Description { get; set; }
        public Foodnutrient[] foodNutrients { get; set; }
    }
    public class Foodnutrient
    {
        public string type { get; set; }
        public Nutrient nutrient { get; set; }
        public int id { get; set; }
        public float amount { get; set; }

        public string nutrientName { get; set; }
        public string unitName { get; set; }
    }

    public class Nutrient
    {
        public int id { get; set; }
        public string number { get; set; }
        public string name { get; set; }
        public int rank { get; set; }
        public string unitName { get; set; }
    }
}