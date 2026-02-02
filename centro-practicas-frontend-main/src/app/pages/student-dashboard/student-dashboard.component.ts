import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-student-dashboard',
  standalone: true, // Este componente no necesita estar en un módulo
  imports: [CommonModule, RouterLink, RouterLinkActive], // Importaciones necesarias para plantillas y navegación
  templateUrl: './student-dashboard.component.html',
  styleUrls: ['./student-dashboard.component.scss']
})
export class StudentDashboardComponent implements OnInit {
  nombreEstudiante: string = 'Estudiante';  // Nombre extraído del token
  iniciales: string = 'EP'; // Iniciales generadas para mostrar en el avatar

  constructor(private router: Router) {}

  ngOnInit(): void {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        // Decodificamos el token JWT para extraer el nombre
        const payload = JSON.parse(atob(token.split('.')[1]));
        this.nombreEstudiante = payload.nombre || 'Estudiante';
        this.iniciales = this.getIniciales(this.nombreEstudiante);
      } catch (error) {
        console.error('Token inválido');
      }
    }
  }

  // Función que toma el nombre completo y devuelve sus iniciales
  getIniciales(nombre: string): string {
    const partes = nombre.split(' ');
    return partes.map(p => p[0]).join('').toUpperCase().slice(0, 2);
  }

  // Cierra sesión: borra el token y redirige al login
  logout(): void {
    localStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
