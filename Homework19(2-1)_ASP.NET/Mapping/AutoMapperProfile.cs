using AutoMapper;
using Homework19_2_1__ASP.NET.Dtos;
using Homework19_2_1__ASP.NET.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Homework19_2_1__ASP.NET.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<ReviewCreateDto, Review>();
            CreateMap<Review, ReviewDto>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.User!.Username));
        }
    }
}
