using AutoMapper;
using SampleWebApiAutomapperDi.Dtos;
using SampleWebApiAutomapperDi.Entities;

namespace SampleWebApiAutomapperDi.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Product , ProductDto>().ReverseMap();
        }
    }
}
