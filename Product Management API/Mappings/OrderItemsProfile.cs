 using AutoMapper;
using Product_Management_API.Data.Entities;
using Product_Management_API.DTO.Category;
using Product_Management_API.DTO.OrderItems;
namespace Product_Management_API.Mappings
{
    public class OrderItemsProfile : Profile
    {
        public OrderItemsProfile() 
        {
            CreateMap<OrderItemsCreateDto, OrderItems>();
            CreateMap<OrderItemsUpdateDto, OrderItems>(); 
            CreateMap<OrderItems,OrderItemsResponseDto>()
                                      .ForMember(dest => dest.ProductName, opt => opt
                                      .MapFrom(src => src.Product.ProductName));
        }
    }
}
