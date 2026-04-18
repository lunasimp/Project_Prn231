using API.DTO;
using API.DTO.Request;
using API.DTO.Response;
using API.Models;
using AutoMapper;

namespace API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Book mappings
            CreateMap<Book, BookResponse>();
            CreateMap<Book, BookDetailResponse>();
            CreateMap<CreateBoookRequest, Book>();
            CreateMap<UpdateBookRequest, Book>();

            // Chapter mappings
            CreateMap<Chapter, ChapterResponse>();
            CreateMap<Chapter, ChapterDetailResponse>();
            CreateMap<AddChapterRequest, Chapter>();
            CreateMap<EditChapterRequest, Chapter>();

            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<User, ProfileResponse>();
            CreateMap<UserDto, User>();

            // Category mappings
            CreateMap<Category, CategoryResponse>();

            // Report mappings
            CreateMap<Report, ReportResponse>();
            CreateMap<ReportRequest, Report>();
        }
    }
}

