using AutoMapper;
using Microsoft.EntityFrameworkCore;
using AvisosAPI.DTOs;
using AvisosAPI.Models.Entities;
using AvisosAPI.Repositories;

namespace AvisosAPI.Services;

public class AvisosService
{
    private readonly Repository<AvisosGenerales> repoGenerales;
    private readonly AvisosContext context;
    private readonly IMapper mapper;

    public AvisosService(Repository<AvisosGenerales> repoGenerales, AvisosContext context, IMapper mapper)
    {
        this.repoGenerales = repoGenerales;
        this.context = context;
        this.mapper = mapper;
    }

    public IEnumerable<AvisoGeneralResponseDTO> GetGeneralesPorEscuela(int idEscuela)
    {
        var ahora = DateTime.Now;

        var avisos = repoGenerales
            .Find(a => a.IdEscuela == idEscuela && a.FechaCaducidad >= ahora)
            .OrderByDescending(a => a.FechaPublicacion);

        return mapper.Map<IEnumerable<AvisoGeneralResponseDTO>>(avisos);
    }

    public AvisoGeneralResponseDTO CrearGeneral(AvisoGeneralRequestDTO avisoDto)
    {
        var fechaCaducidad = avisoDto.FechaCaducidad.Date.AddDays(1).AddTicks(-1);

        var aviso = new AvisosGenerales
        {
            Titulo = avisoDto.Titulo.Trim(),
            Contenido = avisoDto.Contenido.Trim(),
            IdEscuela = avisoDto.IdEscuela,
            FechaPublicacion = DateTime.Now,
            FechaCaducidad = fechaCaducidad
        };

        repoGenerales.Add(aviso);
        repoGenerales.SaveChanges();

        return mapper.Map<AvisoGeneralResponseDTO>(aviso);
    }

    public IEnumerable<AvisoPersonalResponseDTO> GetPersonalesPorAlumno(int idAlumno)
    {
        var ahora = DateTime.Now;

        var avisos = context.AvisosPersonales
            .Include(a => a.IdMaestroNavigation)
            .Where(a => a.IdAlumno == idAlumno && a.FechaCaducidad >= ahora)
            .OrderByDescending(a => a.FechaEnvio)
            .ToList();

        return mapper.Map<IEnumerable<AvisoPersonalResponseDTO>>(avisos);
    }

    public AvisoPersonalResponseDTO? CrearPersonal(AvisoPersonalRequestDTO avisoDto)
    {
        var maestroExiste = context.Maestros.Any(m => m.Id == avisoDto.IdMaestro);
        var alumnoExiste = context.Alumnos.Any(a => a.Id == avisoDto.IdAlumno);

        if (!maestroExiste || !alumnoExiste)
            return null;

        var fechaCaducidad = avisoDto.FechaCaducidad.Date.AddDays(1).AddTicks(-1);

        var aviso = new AvisosPersonales
        {
            Titulo = avisoDto.Titulo.Trim(),
            Contenido = avisoDto.Contenido.Trim(),
            IdMaestro = avisoDto.IdMaestro,
            IdAlumno = avisoDto.IdAlumno,
            FechaEnvio = DateTime.Now,
            FechaCaducidad = fechaCaducidad
        };

        context.AvisosPersonales.Add(aviso);
        context.SaveChanges();

        var avisoCreado = context.AvisosPersonales
            .Include(a => a.IdMaestroNavigation)
            .First(a => a.Id == aviso.Id);

        return mapper.Map<AvisoPersonalResponseDTO>(avisoCreado);
    }

    public AvisoPersonalResponseDTO? MarcarComoLeido(int id)
    {
        var aviso = context.AvisosPersonales
            .Include(a => a.IdMaestroNavigation)
            .FirstOrDefault(a => a.Id == id);

        if (aviso == null) return null;

        if (aviso.FechaLectura == null)
        {
            aviso.FechaLectura = DateTime.Now;
            context.SaveChanges();
        }

        return mapper.Map<AvisoPersonalResponseDTO>(aviso);
    }
}
