using AutoMapper;
using Domain.Entities;
using Application.DTOs;

namespace Infrastructure.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            // PropuestaProyecto <-> Proyecto
            CreateMap<PropuestaProyecto, Proyecto>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => EstadoProyecto.Inactivo))
                .ForMember(dest => dest.FechaCreacion, opt => opt.MapFrom(src => src.FechaEnvio))
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Titulo, opt => opt.MapFrom(src => src.Titulo))
                .ForMember(dest => dest.Descripcion, opt => opt.MapFrom(src => src.Descripcion))
                .ForMember(dest => dest.CreadoPorId, opt => opt.MapFrom(src => src.UsuarioId));

            // Usuario <-> UsuarioDto
            CreateMap<Usuario, UsuarioDto>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()));

            // Proyecto <-> ProyectoDto
            CreateMap<Proyecto, ProyectoDto>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()));

            // UsuarioProyecto <-> UsuarioProyectoDto
            CreateMap<UsuarioProyecto, UsuarioProyectoDto>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol.ToString()))
                .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Nombre : string.Empty))
                .ForMember(dest => dest.NombreProyecto, opt => opt.MapFrom(src => src.Proyecto != null ? src.Proyecto.Titulo : string.Empty));

            // PropuestaProyecto <-> PropuestaProyectoDto
            CreateMap<PropuestaProyecto, PropuestaProyectoDto>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ForMember(dest => dest.NombreUsuario, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Nombre : string.Empty));

            // Postulacion <-> PostulacionDto
            CreateMap<Postulacion, PostulacionDto>()
                .ForMember(dest => dest.Modalidad, opt => opt.MapFrom(src => src.Modalidad.ToString()))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()));

            // DocumentoUsuario <-> DocumentoUsuarioDto
            CreateMap<DocumentoUsuario, DocumentoUsuarioDto>()
                .ForMember(dest => dest.EstadoAprobacion, opt => opt.MapFrom(src => src.EstadoAprobacion.ToString()));

            // Convocatoria <-> ConvocatoriaDto
            CreateMap<Convocatoria, ConvocatoriaDto>()
                .ForMember(dest => dest.EstaActiva, opt => opt.MapFrom(src => src.EstaActiva()))
                .ForMember(dest => dest.NombreAdministrador, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Nombre : string.Empty));
        }
    }
}