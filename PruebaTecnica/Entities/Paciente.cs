namespace PruebaTecnica.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public int TipoDoc { get; set; }
        public string NumeroDoc { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaNac { get; set; }
        public string? Correo { get; set; }
        public int Genero { get; set; }
        public string? Direccion { get; set; }
        public string? Celular { get; set; }
        public bool Activo { get; set; }
    }
}
