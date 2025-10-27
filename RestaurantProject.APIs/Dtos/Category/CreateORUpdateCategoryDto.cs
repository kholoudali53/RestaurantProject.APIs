namespace RestaurantProject.APIs.Dtos.Category
{
    public class CreateORUpdateCategoryDto
    {
        public string Name { get; set; }
        public int? RestaurantId { get; set; }
    }
}
