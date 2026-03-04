using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Yuno.DTO.Rol;
using Yuno.Service.Catalagos;

namespace Yuno.API.Controllers.Catalogos
{
    [Route("api/catalogos/roles")]
    [ApiController]
    public class RolController : ControllerBase
    {
        private readonly IRolService _service;

        public RolController(IRolService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.ObtenerTodosAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var rol = await _service.ObtenerPorIdAsync(id);
            return rol == null ? NotFound() : Ok(rol);
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateRolDto dto)
        {
            var id = await _service.CrearAsync(dto);
            return CreatedAtAction(nameof(Get), new { id }, null);
        }

        [HttpPut]
        public async Task<IActionResult> Put(ActualizarRolDto dto)
            => await _service.ActualizarAsync(dto) ? Ok() : NotFound();

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
            => await _service.EliminarAsync(id) ? Ok() : NotFound();
    }
}
