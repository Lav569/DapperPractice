using AutoMapper;

namespace DbPractice.Models
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductDb, ProductDto>().ReverseMap();
        }
    }
}
