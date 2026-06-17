using AutoMapper;
using AvisosAPI.DTOs;
using AvisosAPI.Models.Entities;

namespace AvisosAPI.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Alumnos, AlumnoResponseDTO>()
            .ForMember(d => d.NombreGrupo, opt => opt.MapFrom(s => s.IdGrupoNavigation.Nombre))
            .ForMember(d => d.NombreEscuela, opt => opt.MapFrom(s => s.IdEscuelaNavigation.Nombre));

        CreateMap<Maestros, MaestroResponseDTO>()
            .ForMember(d => d.NombreGrupo, opt => opt.MapFrom(s => s.IdGrupoNavigation.Nombre))
            .ForMember(d => d.NombreEscuela, opt => opt.MapFrom(s => s.IdEscuelaNavigation.Nombre));

        CreateMap<AvisosGenerales, AvisoGeneralResponseDTO>();

        CreateMap<AvisosPersonales, AvisoPersonalResponseDTO>()
            .ForMember(d => d.NombreMaestro, opt => opt.MapFrom(s => s.IdMaestroNavigation.Nombre));

        CreateMap<Alumnos, AlumnoGrupoResponseDTO>();

        CreateMap<Grupos, GrupoResponseDTO>()
            .ForMember(d => d.NombreEscuela, opt => opt.MapFrom(s => s.IdEscuelaNavigation.Nombre));

        CreateMap<Alumnos, AlumnoDetalleResponseDTO>()
            .ForMember(d => d.NombreGrupo, opt => opt.MapFrom(s => s.IdGrupoNavigation.Nombre));
    }
}
