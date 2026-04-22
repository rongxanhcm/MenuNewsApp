using AutoMapper;
using MenuNewsApp.Application.UseCases.News.Commands;
using MenuNewsApp.Application.UseCases.News.Queries;
using MenuNewsApp.Application.UseCases.News.Commands.CreateNewsCommands;
using MenuNewsApp.Application.UseCases.News.Commands.UpdateNewsCommand;
using MenuNewsApp.Domain;
namespace MenuNewsApp.Application.Common.Mappings
{
    public class NewsProfile : Profile
    {
        public NewsProfile()
        {
            // Dòng này báo cho hệ thống biết: Cho phép tự copy từ Command sang Menu
            CreateMap<CreateNewsCommand, News>();
            CreateMap<UpdateNewsCommand, News>();
            CreateMap<News, NewsDto>()
                  .ForMember(dest => dest.MenuName,
                      opt => opt.MapFrom(src => src.Menu != null ? src.Menu.Name : string.Empty))
                 .ForMember(dest => dest.MenuDescription,
                      opt => opt.MapFrom(src => src.Menu != null ? src.Menu.Description : string.Empty));
        }
    }
}