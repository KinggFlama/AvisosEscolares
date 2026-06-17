using AutoMapper;
using Microsoft.EntityFrameworkCore;
using AvisosAPI.DTOs;
using AvisosAPI.Models.Entities;

namespace AvisosAPI.Services;

public class AutenticacionService
{
    private readonly AvisosContext context;
    private readonly IMapper mapper;

    public AutenticacionService(AvisosContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public AlumnoResponseDTO? LoginAlumno(LoginAlumnoRequestDTO dto)
    {
        var alumno = context.Alumnos
            .Include(a => a.IdGrupoNavigation)
            .Include(a => a.IdEscuelaNavigation)
            .FirstOrDefault(a => a.Clave == dto.Clave && a.Contraseña == dto.Contraseña);

        return alumno == null ? null : mapper.Map<AlumnoResponseDTO>(alumno);
    }

    public MaestroResponseDTO? LoginMaestro(LoginMaestroRequestDTO dto)
    {
        var maestro = context.Maestros
            .Include(m => m.IdGrupoNavigation)
            .Include(m => m.IdEscuelaNavigation)
            .FirstOrDefault(m => m.Clave == dto.Clave && m.Contraseña == dto.Contraseña && m.IdEscuela == dto.IdEscuela);

        return maestro == null ? null : mapper.Map<MaestroResponseDTO>(maestro);
    }
}
