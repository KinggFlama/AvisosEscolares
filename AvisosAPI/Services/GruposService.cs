using AutoMapper;
using Microsoft.EntityFrameworkCore;
using AvisosAPI.DTOs;
using AvisosAPI.Models.Entities;
using AvisosAPI.Repositories;

namespace AvisosAPI.Services;

public class GruposService
{
    private readonly Repository<Grupos> repoGrupos;
    private readonly Repository<Alumnos> repoAlumnos;
    private readonly AvisosContext context;
    private readonly IMapper mapper;

    public GruposService(Repository<Grupos> repoGrupos, Repository<Alumnos> repoAlumnos, AvisosContext context, IMapper mapper)
    {
        this.repoGrupos = repoGrupos;
        this.repoAlumnos = repoAlumnos;
        this.context = context;
        this.mapper = mapper;
    }

    public GrupoResponseDTO? GetGrupo(int idGrupo)
    {
        var grupo = repoGrupos.GetByIdWithIncludes(idGrupo,
            nameof(Grupos.IdEscuelaNavigation),
            nameof(Grupos.Alumnos));

        if (grupo == null) return null;

        var dto = mapper.Map<GrupoResponseDTO>(grupo);
        dto.Alumnos = mapper.Map<List<AlumnoGrupoResponseDTO>>(grupo.Alumnos.OrderBy(a => a.Nombre));

        return dto;
    }

    public AlumnoDetalleResponseDTO? GetAlumnoDetalle(int idAlumno)
    {
        var alumno = context.Alumnos
            .Include(a => a.IdGrupoNavigation)
            .Include(a => a.AvisosPersonales)
                .ThenInclude(ap => ap.IdMaestroNavigation)
            .FirstOrDefault(a => a.Id == idAlumno);

        if (alumno == null) return null;

        var dto = mapper.Map<AlumnoDetalleResponseDTO>(alumno);
        dto.AvisosPersonales = mapper.Map<List<AvisoPersonalResponseDTO>>(
            alumno.AvisosPersonales.OrderByDescending(a => a.FechaEnvio));

        return dto;
    }
}
