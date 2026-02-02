import { Component, OnInit } from '@angular/core';
import { DocumentoService } from '../../core/services/documento.service';
import { Documento } from '../../models/documento/documento.model';
import { FormsModule } from '@angular/forms';


import { CommonModule } from '@angular/common';



@Component({
  selector: 'app-documentos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './documentos.component.html'
})



export class DocumentosComponent implements OnInit {

  documentos: Documento[] = [];
  rol = localStorage.getItem('rol');
  usuarioId = localStorage.getItem('usuarioId');

   archivoSeleccionado!: File;
   tipoDocumento: string = 'Cedula';


  constructor(private documentoService: DocumentoService) {}

  ngOnInit(): void {
    if (this.rol === 'tutor') {
      this.documentoService.obtenerTodos()
        .subscribe(res => this.documentos = res);
    } else {
      this.documentoService.obtenerPorUsuario(this.usuarioId!)
        .subscribe(res => this.documentos = res);
    }
  }

  aprobar(id: string) {
    this.documentoService.aprobar(id)
      .subscribe(() => this.ngOnInit());
  }

  rechazar(id: string) {
    this.documentoService.rechazar(id)
      .subscribe(() => this.ngOnInit());
  }

  onFileSelected(event: any) {
    this.archivoSeleccionado = event.target.files[0];
  }

  subir() {
    if (!this.archivoSeleccionado) {
      alert('Selecciona un archivo');
      return;
    }

    const formData = new FormData();
    formData.append('archivo', this.archivoSeleccionado);
    formData.append('usuarioId', this.usuarioId!);
    formData.append('tipoDocumento', this.tipoDocumento);

    this.documentoService.subirArchivo(formData)
      .subscribe({
        next: () => {
          alert('Documento subido');
          this.ngOnInit(); // recargar tabla
        },
        error: () => alert('Error al subir archivo')
      });
  }

}
