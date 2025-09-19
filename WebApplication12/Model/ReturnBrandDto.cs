namespace WebApplication12.Model
{
    public class ReturnBrandDto
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public List<ModelDtoInBrand> modelDtoInBrands { get; set; }
    }
    public class ModelDtoInBrand
    {
        public string Name { get; set; }
        public string Country { get; set; }

    }
}
