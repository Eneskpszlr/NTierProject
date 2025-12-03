using AutoMapper;
using Project.Bll.Dtos;
using Project.Concracts.Models.RequestModels.Categories;
using Project.Concracts.Models.RequestModels.AppUserProfiles;
using Project.Concracts.Models.RequestModels.AppUsers;
using Project.Concracts.Models.RequestModels.OrderDetails;
using Project.Concracts.Models.RequestModels.Orders;
using Project.Concracts.Models.RequestModels.Products;
using Project.Concracts.Models.ResponseModels.AppUserProfiles;
using Project.Concracts.Models.ResponseModels.AppUsers;
using Project.Concracts.Models.ResponseModels.Categories;
using Project.Concracts.Models.ResponseModels.OrderDetails;
using Project.Concracts.Models.ResponseModels.Orders;
using Project.Concracts.Models.ResponseModels.Products;

namespace Project.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCategoryRequestModel, CategoryDto>();
            CreateMap<UpdateCategoryRequestModel, CategoryDto>();
            CreateMap<CategoryDto, CategoryResponseModel>();

            CreateMap<CreateAppUserRequestModel, AppUserDto>();
            CreateMap<UpdateAppUserRequestModel, AppUserDto>();
            CreateMap<AppUserDto, AppUserResponseModel>();

            CreateMap<CreateAppUserProfileRequestModel, AppUserProfileDto>();
            CreateMap<UpdateAppUserProfileRequestModel, AppUserProfileDto>();
            CreateMap<AppUserProfileDto, AppUserProfileResponseModel>();

            CreateMap<CreateProductRequestModel, ProductDto>();
            CreateMap<UpdateProductRequestModel, ProductDto>();
            CreateMap<ProductDto, ProductResponseModel>();

            CreateMap<CreateOrderRequestModel, OrderDto>();
            CreateMap<UpdateOrderRequestModel, OrderDto>();
            CreateMap<OrderDto, OrderResponseModel>();

            CreateMap<CreateOrderDetailRequestModel, OrderDetailDto>();
            CreateMap<UpdateOrderDetailRequestModel, OrderDetailDto>();
            CreateMap<OrderDetailDto, OrderDetailResponseModel>();
        }
    }
}
