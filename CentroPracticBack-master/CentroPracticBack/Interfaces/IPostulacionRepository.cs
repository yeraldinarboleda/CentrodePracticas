using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Repositories
{
    public interface IPostulacionRepository
    {
        Task AgregarAsync(Postulacion postulacion);
        Task ActualizarAsync(Postulacion postulacion);
        Task<Postulacion?> ObtenerPorIdAsync(Guid id);
        Task<IEnumerable<Postulacion>> ObtenerPorEstadoAsync(EstadoPostulacion estado);
        Task<IEnumerable<Postulacion>> ObtenerPorUsuarioIdAsync(Guid usuarioId);
        Task<IEnumerable<Postulacion>> ObtenerTodasAsync();
        Task EliminarAsync(Guid id);
    }
}