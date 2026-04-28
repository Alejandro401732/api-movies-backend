using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using AutoMapper;

namespace API.W.Movies.MoviesMapper
{
    public class Mappers : Profile
    {
        public Mappers()
        {
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, CategoryCreateUpdateDto>().ReverseMap();

            CreateMap<Movie, MovieDto>()
                .ForMember(dest => dest.CategoryName,
                           opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                .ForMember(dest => dest.AverageRating, opt => opt.Ignore())
                .ForMember(dest => dest.RatingCount, opt => opt.Ignore())
                .ForMember(dest => dest.CommentCount, opt => opt.Ignore());
            CreateMap<MovieDto, Movie>()
                .ForMember(dest => dest.Category, opt => opt.Ignore());
            CreateMap<Movie, MovieCreateUpdateDto>().ReverseMap();

            CreateMap<User, UserDto>();

            CreateMap<Rating, RatingDto>()
                .ForMember(dest => dest.Username,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Username : null));

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.Username,
                           opt => opt.MapFrom(src => src.User != null ? src.User.Username : null))
                .ForMember(dest => dest.UserFullName,
                           opt => opt.MapFrom(src => src.User != null ? src.User.FullName : null));
        }
    }
}
