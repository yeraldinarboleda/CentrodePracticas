import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-postular-dialog',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './postular-dialog.component.html',
  styleUrls: ['./postular-dialog.component.scss']
})
export class PostularDialogComponent {
  @Input() proyecto: any = null;
  @Output() cerrar = new EventEmitter<void>();

  postular(): void {
    alert(`¡Te has postulado al proyecto "${this.proyecto.nombre}"!`);
    this.cerrar.emit();
  }
}
