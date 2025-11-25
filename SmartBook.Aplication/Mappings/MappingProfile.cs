using AutoMapper;
using SmartBook.Domain.Dtos.Request;
using SmartBook.Domain.Dtos.Response;
using SmartBook.Domain.Entities;

namespace SmartBook.Application.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
          
            CreateMap<ClienteRequestDto, Cliente>();
            CreateMap<Cliente, ClienteResponseDto>();


            CreateMap<UsuarioRequestDto, Usuario>();
            CreateMap<Usuario, UsuarioResponseDto>()
                .ForMember(dest => dest.Rol,
                           opt => opt.MapFrom(src => src.Rol == 1 ? "Administrador" : "Vendedor"));


           
            CreateMap<LibroRequestDto, Libro>();
            CreateMap<Libro, LibroResponseDto>()
                .ForMember(dest => dest.Tipo,
                           opt => opt.MapFrom(src => src.Tipo == 1 ? "Student's Book" : "Workbook"));


        
            CreateMap<IngresoRequestDto, Ingreso>();
            CreateMap<Ingreso, IngresoResponseDto>()
                .ForMember(dest => dest.TotalCompra,
                           opt => opt.MapFrom(src => src.ValorCompra * src.Unidades));


           
            CreateMap<VentaRequestDto, Venta>();
            CreateMap<Venta, VentaResponseDto>();


         
            CreateMap<DetalleVentaRequestDto, DetalleVenta>();
            CreateMap<DetalleVenta, DetalleVentaResponseDto>();


           
            CreateMap<Ingreso, InventarioResponseDto>()
                .ForMember(dest => dest.UnidadesIngresadas, opt => opt.MapFrom(src => src.Unidades))
                .ForMember(dest => dest.FechaIngreso, opt => opt.MapFrom(src => src.Fecha))
                .ForMember(dest => dest.Libro, opt => opt.MapFrom(src => src.Libro));
        }
    }
}
