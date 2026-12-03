using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Dtos
{
    public class CreatePacienteDto
    {
        [Required(ErrorMessage = "El tipo de documento es obligatorio.")]
        public int TipoDoc { get; set; }

        [Required(ErrorMessage = "El número de documento es obligatorio.")]
        [MaxLength(20)]
        public string NumeroDoc { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        public DateTime FechaNac { get; set; }

        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        [MaxLength(100)]
        public string? Correo { get; set; }

        [Required(ErrorMessage = "El género es obligatorio.")]
        public int Genero { get; set; }

        [MaxLength(100)]
        public string? Direccion { get; set; }

        [MaxLength(15)]
        public string? Celular { get; set; }
    }

    public class UpdatePacienteDto : CreatePacienteDto
    {
        public int Id { get; set; }
        public bool Activo { get; set; } = true;
    }
}
