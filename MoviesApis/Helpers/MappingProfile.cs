using AutoMapper;
using MoviesApis.Dtos;
using MoviesApis.Models;

namespace MoviesApis.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            //CreateMap<Genera, GeneraDto>();

            // للعرض (GET)
            CreateMap<Movie, MoviesDetailsDto>();
            // للاضافة والتعديل (POST, PUT)
            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.Poster, opt => opt.Ignore());   




        }
    }
}
