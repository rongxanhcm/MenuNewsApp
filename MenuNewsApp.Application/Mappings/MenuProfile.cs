using AutoMapper;
using MenuNewsApp.Application.UseCases.Menus.Commands.CreateMenuCommands;
using MenuNewsApp.Application.UseCases.Menus.Commands.UpdateMenuCommand;
using MenuNewsApp.Application.UseCases.Menus.Queries;
using MenuNewsApp.Domain;

namespace MenuNewsApp.Application.Common.Mappings
{
    public class MenuProfile : Profile
    {
        public MenuProfile()
        {
            // Dòng này báo cho hệ thống biết: Cho phép tự copy từ Command sang Menu
            CreateMap<CreateMenuCommand, Menu>();
            CreateMap<UpdateMenuCommand, Menu>();
            CreateMap<Menu, MenuDto>();
        }
    }
}