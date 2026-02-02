export interface Documento {
  id: string;
  usuarioId: string;
  nombreArchivo: string;
  tipoDocumento: string;
  urlArchivo: string;
  fechaSubida: string;
  estadoAprobacion: 'Pendiente' | 'Aprobado' | 'Rechazado';
}
