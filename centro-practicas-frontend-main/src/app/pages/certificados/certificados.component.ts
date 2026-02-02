import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';

@Component({
  selector: 'app-certificados',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './certificados.component.html',
  styleUrls: ['./certificados.component.scss']
})
export class CertificadosComponent {
  // Archivo que el usuario selecciona para subir
  archivoSeleccionado: File | null = null;

  // URL del certificado aprobado y listo para descarga (simulado o traído del backend)
  urlCertificado: string = 'https://example.com/tu-certificado.pdf';

  // Estado para mostrar el botón de descarga
  certificadoDisponible: boolean = true;

  constructor(private http: HttpClient, private router: Router) {}

  // Detecta el archivo seleccionado
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files?.length) {
      this.archivoSeleccionado = input.files[0];
    }
  }

  // Sube el archivo al servidor vía POST
  subirArchivo(): void {
    if (!this.archivoSeleccionado) return;

    const formData = new FormData();
    formData.append('documento', this.archivoSeleccionado);

    this.http.post('https://api.cppc.com/certificados/upload', formData).subscribe({
      next: () => {
        alert('Documento enviado correctamente');
        this.archivoSeleccionado = null;

        // Aquí podrías activar un mensaje visual en lugar de alert
        // También puedes actualizar el estado del certificado
      },
      error: () => {
        alert('Error al subir el documento');
      }
    });
  }

  // Redirige al dashboard del estudiante al hacer clic en la "X"
  volverAlDashboard(): void {
    this.router.navigate(['/student-dashboard']);
  }
}
