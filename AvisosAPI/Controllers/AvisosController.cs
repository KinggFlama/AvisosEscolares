using Microsoft.AspNetCore.Mvc;
using AvisosAPI.DTOs;
using AvisosAPI.Services;

namespace AvisosAPI.Controllers;

[ApiController]
[Route("api/avisos")]
public class AvisosController : ControllerBase
{
    private readonly AvisosService service;

    public AvisosController(AvisosService service)
    {
        this.service = service;
    }

    [HttpGet("generales/{idEscuela}")]
    public IActionResult GetGenerales(int idEscuela)
    {
        var resultado = service.GetGeneralesPorEscuela(idEscuela);
        return Ok(resultado);
    }

    [HttpPost("generales")]
    public IActionResult CrearGeneral(AvisoGeneralRequestDTO aviso)
    {
        if (string.IsNullOrWhiteSpace(aviso.Titulo))
            return BadRequest("El título es obligatorio.");

        if (aviso.Titulo.Length > 100)
            return BadRequest("El título no puede tener más de 100 caracteres.");

        if (string.IsNullOrWhiteSpace(aviso.Contenido))
            return BadRequest("El contenido es obligatorio.");

        if (aviso.Contenido.Length > 1000)
            return BadRequest("El contenido no puede tener más de 1000 caracteres.");

        if (aviso.IdEscuela <= 0)
            return BadRequest("La escuela es obligatoria.");

        if (aviso.FechaCaducidad.Date < DateTime.Today)
            return BadRequest("La fecha de caducidad no puede ser anterior a hoy.");

        var resultado = service.CrearGeneral(aviso);
        return CreatedAtAction(nameof(GetGenerales), new { idEscuela = aviso.IdEscuela }, resultado);
    }

    [HttpGet("personales/{idAlumno}")]
    public IActionResult GetPersonales(int idAlumno)
    {
        var resultado = service.GetPersonalesPorAlumno(idAlumno);
        return Ok(resultado);
    }

    [HttpPost("personales")]
    public IActionResult CrearPersonal(AvisoPersonalRequestDTO aviso)
    {
        if (string.IsNullOrWhiteSpace(aviso.Titulo))
            return BadRequest("El título es obligatorio.");

        if (aviso.Titulo.Length > 100)
            return BadRequest("El título no puede tener más de 100 caracteres.");

        if (string.IsNullOrWhiteSpace(aviso.Contenido))
            return BadRequest("El contenido es obligatorio.");

        if (aviso.Contenido.Length > 1000)
            return BadRequest("El contenido no puede tener más de 1000 caracteres.");

        if (aviso.IdMaestro <= 0)
            return BadRequest("El maestro es obligatorio.");

        if (aviso.IdAlumno <= 0)
            return BadRequest("El alumno es obligatorio.");

        if (aviso.FechaCaducidad.Date < DateTime.Today)
            return BadRequest("La fecha de vencimiento no puede ser anterior a hoy.");

        var resultado = service.CrearPersonal(aviso);
        return resultado == null ? NotFound() : CreatedAtAction(nameof(GetPersonales), new { idAlumno = aviso.IdAlumno }, resultado);
    }

    [HttpPut("personales/{id}/leido")]
    public IActionResult MarcarLeido(int id)
    {
        var resultado = service.MarcarComoLeido(id);
        return resultado == null ? NotFound() : Ok(resultado);
    }
}
