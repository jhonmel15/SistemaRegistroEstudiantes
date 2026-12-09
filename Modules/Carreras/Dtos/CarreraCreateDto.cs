using System.ComponentModel.DataAnnotations;

namespace SistemaRegistroEstudiantes.Modules.Carreras.Dtos;

public class CarreraCreateDto
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [MinLength(3, ErrorMessage = "El nombre debe tener mínimo 3 caracteres")]
    [MaxLength(150, ErrorMessage = "El nombre no puede tener más de 150 caracteres")]
    public required string Nombre { get; set; }

    [Required(ErrorMessage = "El código es requerido")]
    [MinLength(2, ErrorMessage = "El código debe tener mínimo 2 caracteres")]
    [MaxLength(20, ErrorMessage = "El código no puede tener más de 20 caracteres")]
    public required string Codigo { get; set; }
}