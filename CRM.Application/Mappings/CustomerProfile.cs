using AutoMapper;
using CRM.Application.Dtos.Customer;
using CRM.Domain.Models;

namespace CRM.Application.Mappings
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerDto>()
                .ForMember(d => d.Id, s => s.MapFrom(src => src.CustomerId))
                .ForMember(d => d.Code, s => s.MapFrom(src => src.CustomerCode))
                .ForMember(d => d.Name, s => s.MapFrom(src => src.CustomerName))
                .ForMember(d => d.Phone, s => s.MapFrom(src => src.CustomerPhone))
                .ForMember(d => d.Email, s => s.MapFrom(src => src.CustomerEmail))
                .ForMember(d => d.Address, s => s.MapFrom(src => src.CustomerAddress))
                .ForMember(d => d.Description, s => s.MapFrom(src => src.CustomerDescription));

        }
    }
}
