import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-proyectos',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './proyectos.component.html',
  styleUrls: ['./proyectos.component.scss']
})
export class ProyectosComponent {
  proyectoActivo: any = null;

  proyectos = [
    {
      titulo: 'Gestión del tiempo y afrontamiento',
      categoria: 'Psicología',
      descripcion: 'Fortalecimiento de la salud mental y bienestar de estudiantes foráneos.',
      imagen: 'assets/proyectos/gestion-tiempo.webp',
      imagenModal: 'assets/modal/gestiontiempolibre.png'
    },
    {
      titulo: 'Cine Foro Cantaleta',
      categoria: 'Filosofía / Comunicación',
      descripcion: 'Espacio de pensamiento crítico y diálogo a través del cine.',
      imagen: 'assets/proyectos/cine-foro.webp',
      imagenModal: 'assets/modal/cinecantaleta.png'
    },
    {
      titulo: 'Jardín de Memoria',
      categoria: 'Filosofía',
      descripcion: 'Rito filosófico y colectivo para trabajar el duelo y la memoria.',
      imagen: 'assets/proyectos/jardindemomoria.webp',
      imagenModal: 'assets/modal/jardinmemorias.png'
    },
    {
      titulo: 'Yoga y Género',
      categoria: 'Artes Escénicas',
      descripcion: 'Autocuidado, cuerpo y prevención de violencias desde el movimiento.',
      imagen: 'assets/proyectos/yoga.webp',
      imagenModal: 'assets/modal/autocuidado.png'
    },
    {
      titulo: 'Proyecto de Bilingüismo',
      categoria: 'Lenguas Modernas',
      descripcion: 'Acompañamiento en aprendizaje de segundo idioma para funcionarios.',
      imagen: 'assets/proyectos/bilinguismo.webp',
      imagenModal: 'assets/modal/bilinguismo.png'
    },
    {
      titulo: 'Expresión Corporal',
      categoria: 'Artes Escénicas',
      descripcion: 'Desarrollo de habilidades expresivas y comunicativas en bienestar.',
      imagen: 'assets/proyectos/expresion-corporal.webp',
      imagenModal: 'assets/modal/expresioncorporal.png'
    },
    {
      titulo: 'Imaginarios Sociales',
      categoria: 'Sociología',
      descripcion: 'Exploración de problemáticas y representaciones en la sede Bicentenario.',
      imagen: 'assets/proyectos/imaginariossociales.webp',
      imagenModal: 'assets/modal/imaginariossociales.png'
    },
    {
      titulo: 'Música y Bienestar',
      categoria: 'Licenciatura en Música',
      descripcion: 'Apoyo musical a eventos y espacios institucionales de la Universidad.',
      imagen: 'assets/proyectos/musicaproyecto.webp',
      imagenModal: 'assets/modal/musicabienestar.png'
    },
    {
      titulo: 'Participación Política Indígena',
      categoria: 'Trabajo Social',
      descripcion: 'Fortalecimiento político y cultural de los estudiantes indígenas.',
      imagen: 'assets/proyectos/participacion-politica.webp',
      imagenModal: 'assets/modal/indigena.png'
    },
    {
      titulo: 'Uso Responsable de los Espacios',
      categoria: 'Antropología / Filosofía',
      descripcion: 'Reflexión crítica sobre convivencia, drogas y espacios institucionales.',
      imagen: 'assets/proyectos/uso-responsable-espacios.webp',
      imagenModal: 'assets/modal/usoresponsablespacios.png'
    },
    {
      titulo: 'Salud Mental y Cultura del Cuidado',
      categoria: 'Psicología',
      descripcion: 'Cuidado emocional y prevención de violencias con enfoque cultural.',
      imagen: 'assets/proyectos/saludmental.webp',
      imagenModal: 'assets/modal/prevencionviolenciadegenero.png'
    }
  ];

  abrirDetalles(proyecto: any): void {
    this.proyectoActivo = proyecto;
  }

  cerrarDetalles(): void {
    this.proyectoActivo = null;
  }
}
