using Microsoft.EntityFrameworkCore;
using SistemaRegistroEstudiantes.Data;
using SistemaRegistroEstudiantes.Modules.Estudiantes;
using SistemaRegistroEstudiantes.Exceptions;
using SistemaRegistroEstudiantes.Modules.Carreras;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCarreraModule();
builder.Services.AddEstudianteModule();
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();

app.Run("http://localhost:1515");