using Microsoft.AspNetCore.Mvc;
using AvisosAPI.Services;

namespace AvisosAPI.Controllers;

[ApiController]
[Route("api/grupos")]
public class GruposController : ControllerBase
{
    private readonly GruposService service;

    public GruposController(GruposService service)
    {
        this.service = service;
    }

    [HttpGet("{idGrupo}")]
    public IActionResult GetGrupo(int idGrupo)
    {
        var resultado = service.GetGrupo(idGrupo);
        return resultado == null ? NotFound() : Ok(resultado);
    }

    [HttpGet("alumnos/{idAlumno}")]
    public IActionResult GetAlumnoDetalle(int idAlumno)
    {
        var resultado = service.GetAlumnoDetalle(idAlumno);
        return resultado == null ? NotFound() : Ok(resultado);
    }
}
