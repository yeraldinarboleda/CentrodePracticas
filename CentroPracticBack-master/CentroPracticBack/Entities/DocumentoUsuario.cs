namespace Domain.Entities
{
    public enum EstadoAprobacionDocumento
    {
        Pendiente,
        Aprobado,
        Rechazado
    }

    public class DocumentoUsuario
    {
        public Guid Id { get;  set; }
        public Guid UsuarioId { get;  set; }
        public string NombreArchivo { get;  set; }
        public string TipoDocumento { get;  set; }
        public string UrlArchivo { get;  set; }
        public DateTime FechaSubida { get;  set; }
        public EstadoAprobacionDocumento EstadoAprobacion { get;  set; }
        public Usuario Usuario { get;  set; }

        public DocumentoUsuario() { }

        public DocumentoUsuario(Guid usuarioId, string nombreArchivo, string tipoDocumento, string urlArchivo)
        {
            Id = Guid.NewGuid();
            UsuarioId = usuarioId;
            NombreArchivo = nombreArchivo;
            TipoDocumento = tipoDocumento;
            UrlArchivo = urlArchivo;
            FechaSubida = DateTime.UtcNow;
            EstadoAprobacion = EstadoAprobacionDocumento.Pendiente;
        }

        public void Aprobar() => EstadoAprobacion = EstadoAprobacionDocumento.Aprobado;

        public void Rechazar() => EstadoAprobacion = EstadoAprobacionDocumento.Rechazado;
    }
}
