using Microsoft.EntityFrameworkCore;
using SistemaRegistroEstudiantes.Data;
using SistemaRegistroEstudiantes.Modules.Estudiantes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEstudianteModule();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();

app.Run("http://localhost:1515");