namespace WebApplication12.Model
{
    public class Brand: BaseEntity
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public List<Model> models { get; set; }

    }
}
