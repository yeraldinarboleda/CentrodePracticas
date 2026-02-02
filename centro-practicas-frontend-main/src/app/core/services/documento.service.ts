import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Documento } from '../../models/documento/documento.model';

@Injectable({ providedIn: 'root' })


export class DocumentoService {
  private api = 'http://localhost:5000/api/documentos';

  constructor(private http: HttpClient) {}

  obtenerPorUsuario(usuarioId: string) {
    return this.http.get<Documento[]>(`${this.api}/usuario/${usuarioId}`);
  }

  obtenerTodos() {
    return this.http.get<Documento[]>(this.api);
  }

  aprobar(id: string) {
  return this.http.put(`${this.api}/${id}/aprobar`, {});
}

rechazar(id: string) {
  return this.http.put(`${this.api}/${id}/rechazar`, {});
}

  subirArchivo(formData: FormData) {
  return this.http.post(`${this.api}/subir`, formData);
}


}
