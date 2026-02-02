using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IConvocatoriaService
    {
        Task<Convocatoria> CrearConvocatoriaAsync(Guid proyectoId, string descripcion, DateTime fechaInicio, DateTime fechaFin);
        Task CerrarConvocatoriaAsync(Guid convocatoriaId);
        Task ReabrirConvocatoriaAsync(Guid convocatoriaId);
        Task<bool> EstaActivaAsync(Guid convocatoriaId);
        Task AgregarPostulacionAsync(Guid convocatoriaId, Postulacion postulacion);
        Task<Convocatoria> ObtenerConvocatoriaPorIdAsync(Guid convocatoriaId);
        Task<IEnumerable<Convocatoria>> ObtenerConvocatoriasAsync();
        Task ActualizarConvocatoriaAsync(Convocatoria convocatoria);
        Task EliminarConvocatoriaAsync(Guid convocatoriaId);
    }
}
