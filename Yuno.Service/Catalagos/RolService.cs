using Yuno.DTO.Rol;
using Yuno.Model;
using Yuno.Repository.Abstractions;

namespace Yuno.Service.Catalagos
{
    public class RolService : IRolService
    {
        private readonly IRolRepository _repository;

        public RolService(IRolRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RolDto>> ObtenerTodosAsync()
        {
            var roles = await _repository.ObtenerTodosAsync();

            return roles.Select(r => new RolDto
            {
                RolRol = r.RolRol,
                RolNombre = r.RolNombre
            });
        }

        public async Task<RolDto?> ObtenerPorIdAsync(int id)
        {
            var rol = await _repository.ObtenerPorIdAsync(id);
            if (rol == null) return null;

            return new RolDto
            {
                RolRol = rol.RolRol,
                RolNombre = rol.RolNombre
            };
        }

        public async Task<int> CrearAsync(CreateRolDto dto)
        {
            var rol = new Rol { RolNombre = dto.RolNombre };
            return await _repository.CrearAsync(rol);
        }

        public async Task<bool> ActualizarAsync(ActualizarRolDto dto)
        {
            var rol = new Rol
            {
                RolRol = dto.RolRol,
                RolNombre = dto.RolNombre
            };

            return await _repository.ActualizarAsync(rol);
        }

        public Task<bool> EliminarAsync(int id)
            => _repository.EliminarAsync(id);
    }
}
