using PruebaTecnica.Dtos;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Mappers
{
    public static class PacienteMapper
    {
        public static Paciente ToEntity(this CreatePacienteDto dto)
        {
            return new Paciente
            {
                TipoDoc = dto.TipoDoc,
                NumeroDoc = dto.NumeroDoc,
                Nombre = dto.Nombre,
                FechaNac = dto.FechaNac,
                Correo = dto.Correo,
                Genero = dto.Genero,
                Direccion = dto.Direccion,
                Celular = dto.Celular,
                Activo = true
            };
        }

        public static Paciente ToEntity(this UpdatePacienteDto dto, int id)
        {
            return new Paciente
            {
                Id = id,
                TipoDoc = dto.TipoDoc,
                NumeroDoc = dto.NumeroDoc,
                Nombre = dto.Nombre,
                FechaNac = dto.FechaNac,
                Correo = dto.Correo,
                Genero = dto.Genero,
                Direccion = dto.Direccion,
                Celular = dto.Celular,
                Activo = dto.Activo
            };
        }
    }
}
