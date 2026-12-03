using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Dtos;
using PruebaTecnica.Entities;

namespace PruebaTecnica.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _service;

        public PacientesController(IPacienteService service)
        {
            _service = service;
        }

        // GET: api/pacientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pacientes = await _service.GetAllAsync();
            return Ok(pacientes);
        }

        // GET: api/pacientes/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var paciente = await _service.GetByIdAsync(id);
                return paciente is null ? NotFound(new { mensaje = "Paciente no encontrado." }) : Ok(paciente);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        // POST: api/pacientes
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePacienteDto paciente)
        {
            int nuevoId = await _service.CreateAsync(paciente);
            //paciente.Id = nuevoId;
            return StatusCode(StatusCodes.Status201Created, new
            {
                id = nuevoId,
                mensaje = "Paciente registrado correctamente."
            });
        }

        // PUT: api/pacientes/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePacienteDto paciente)
        {
            bool actualizado = await _service.UpdateAsync(id, paciente);
            return actualizado
                ? Ok(new { mensaje = "Paciente actualizado correctamente." })
                : NotFound(new { mensaje = "Paciente no encontrado." });
                }

        // DELETE: api/pacientes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            bool eliminado = await _service.DeleteAsync(id);
            return eliminado ? NoContent() : NotFound(new { mensaje = "Paciente no encontrado." });
        }
    }
}
