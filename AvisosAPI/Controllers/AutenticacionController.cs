using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using AvisosAPI.DTOs;
using AvisosAPI.Services;

namespace AvisosAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacionController : ControllerBase
{
    private readonly AutenticacionService service;
    private readonly IValidator<LoginAlumnoRequestDTO> validadorAlumno;
    private readonly IValidator<LoginMaestroRequestDTO> validadorMaestro;

    public AutenticacionController(
        AutenticacionService service,
        IValidator<LoginAlumnoRequestDTO> validadorAlumno,
        IValidator<LoginMaestroRequestDTO> validadorMaestro)
    {
        this.service = service;
        this.validadorAlumno = validadorAlumno;
        this.validadorMaestro = validadorMaestro;
    }

    [HttpPost("alumno")]
    public IActionResult LoginAlumno(LoginAlumnoRequestDTO dto)
    {
        var validacion = validadorAlumno.Validate(dto);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));

        var alumno = service.LoginAlumno(dto);
        return alumno == null ? Unauthorized() : Ok(alumno);
    }

    [HttpPost("maestro")]
    public IActionResult LoginMaestro(LoginMaestroRequestDTO dto)
    {
        var validacion = validadorMaestro.Validate(dto);
        if (!validacion.IsValid)
            return BadRequest(validacion.Errors.Select(e => e.ErrorMessage));

        var maestro = service.LoginMaestro(dto);
        return maestro == null ? Unauthorized() : Ok(maestro);
    }
}
