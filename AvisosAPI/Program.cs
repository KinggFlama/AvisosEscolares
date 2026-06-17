using FluentValidation;
using Microsoft.EntityFrameworkCore;
using AvisosAPI.DTOs;
using AvisosAPI.Mappings;
using AvisosAPI.Models.Entities;
using AvisosAPI.Repositories;
using AvisosAPI.Services;
using AvisosAPI.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AvisosContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

builder.Services.AddScoped(typeof(Repository<>), typeof(Repository<>));

builder.Services.AddScoped<AutenticacionService>();
builder.Services.AddScoped<AvisosService>();
builder.Services.AddScoped<GruposService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IValidator<LoginAlumnoRequestDTO>, LoginAlumnoValidator>();
builder.Services.AddScoped<IValidator<LoginMaestroRequestDTO>, LoginMaestroValidator>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AvisosContext>();
    db.Database.EnsureCreated();
}

app.Run();
