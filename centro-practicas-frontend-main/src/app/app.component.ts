import { Component } from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

import { RouterOutlet } from '@angular/router';
import { NgClass, CommonModule } from '@angular/common';
import { NavbarComponent } from './shared/navbar/navbar.component';
import { FooterComponent } from './shared/footer/footer.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    RouterOutlet,
    NgClass,
    CommonModule,
    NavbarComponent,
    FooterComponent
  ],
  template: `
    <div [ngClass]="{ 'nosotros-layout': isNosotrosRoute }">
      <app-navbar
        *ngIf="!hideLayout"
        [ngClass]="{ 'navbar-nosotros': isNosotrosRoute }"
      ></app-navbar>

      <main class="main-layout">
        <router-outlet></router-outlet>
      </main>

      <app-footer
        *ngIf="!hideLayout"
        [ngClass]="{ 'footer-nosotros': isNosotrosRoute }"
      ></app-footer>
    </div>
  `
})
export class AppComponent {
  isNosotrosRoute = false;
  hideLayout = false;

  constructor(private router: Router) {
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe((event: NavigationEnd) => {
        const url = event.urlAfterRedirects;

        // Estilo especial para /nosotros
        this.isNosotrosRoute = url.startsWith('/nosotros');
        document.body.classList.toggle('navbar-nosotros', this.isNosotrosRoute);

        // Ocultar layout en vistas públicas y privadas específicas
        const rutasSinLayout = [
          '/login',
          '/register',
          '/recuperar',
          '/student-dashboard',
          '/certificados',
          '/postular'
        ];

        this.hideLayout = rutasSinLayout.some(ruta => url.startsWith(ruta));
      });
  }
}
