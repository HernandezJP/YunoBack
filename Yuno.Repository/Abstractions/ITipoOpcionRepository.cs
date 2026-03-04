
using Yuno.Model;

namespace Yuno.Repository.Abstractions
{
    public interface ITipoOpcionRepository
    {
        Task<IEnumerable<TipoOpcion>> ObtenerTodosAsync();


    }
}
