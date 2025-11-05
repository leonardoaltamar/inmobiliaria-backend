using AutoMapper;
using inmobiliaria_backend.Application.DTOs;
using inmobiliaria_backend.Domain.Entities;

namespace inmobiliaria_backend.Application.Mappings;

public class PropertyMappingProfile : Profile
{
    public PropertyMappingProfile()
    {
        // Owner mappings
        CreateMap<Owner, OwnerDto>()
            .ReverseMap();
            
        CreateMap<CreateOwnerDto, Owner>()
            .ForMember(dest => dest.IdOwner, opt => opt.Ignore())
            .ForMember(dest => dest.Properties, opt => opt.Ignore());
        
        // Property mappings
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.MainImage, opt => opt.MapFrom(src => 
                src.PropertyImages.Where(pi => pi.Enabled).FirstOrDefault()))
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ReverseMap();
            
        CreateMap<CreatePropertyDto, Property>()
            .ForMember(dest => dest.IdProperty, opt => opt.Ignore())
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyImages, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyTraces, opt => opt.Ignore());
            
        CreateMap<UpdatePropertyDto, Property>()
            .ForMember(dest => dest.IdProperty, opt => opt.Ignore())
            .ForMember(dest => dest.Owner, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyImages, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyTraces, opt => opt.Ignore());
        
        // PropertyImage mappings
        CreateMap<PropertyImage, PropertyImageDto>()
            .ForMember(dest => dest.IdProperty, opt => opt.MapFrom(src => src.IdProperty))
            .ReverseMap();
        
        // PropertyTrace mappings
        CreateMap<PropertyTrace, PropertyTraceDto>()
            .ReverseMap();
            
        CreateMap<CreatePropertyTraceDto, PropertyTrace>()
            .ForMember(dest => dest.IdPropertyTrace, opt => opt.Ignore())
            .ForMember(dest => dest.Property, opt => opt.Ignore());
    }
}