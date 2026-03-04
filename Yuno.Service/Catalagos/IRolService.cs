using Yuno.DTO.Rol;

namespace Yuno.Service.Catalagos
{
    public interface IRolService
    {
        Task<IEnumerable<RolDto>> ObtenerTodosAsync();
        Task<RolDto?> ObtenerPorIdAsync(int id);
        Task<int> CrearAsync(CreateRolDto dto);
        Task<bool> ActualizarAsync(ActualizarRolDto dto);
        Task<bool> EliminarAsync(int id);
    }
}
