using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interfaces
{
    public interface IConvocatoriaRepository
    {
        Task AgregarAsync(Convocatoria convocatoria);
        Task ActualizarAsync(Convocatoria convocatoria);
        Task<Convocatoria?> ObtenerPorIdAsync(Guid id);
        Task<IEnumerable<Convocatoria>> ObtenerTodasAsync();
        Task<IEnumerable<Convocatoria>> ObtenerPorProyectoIdAsync(Guid proyectoId);
        Task EliminarAsync(Guid id);
    }
}