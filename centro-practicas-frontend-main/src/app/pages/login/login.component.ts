import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LoginCredentials } from '../../models/usuario/login-credentials.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  loginForm: FormGroup;
  showPassword: boolean = false;
  errorMessage: string | null = null;

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private authService: AuthService
  ) {
    this.loginForm = this.fb.group({
      correo: ['', [Validators.required, Validators.email]],
      contraseña: ['', Validators.required]
    });
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

onSubmit(): void {
  this.errorMessage = null;

  if (this.loginForm.valid) {
    const credentials = {
      correo: this.loginForm.value.correo,
      contraseña: this.loginForm.value.contraseña
    };

    this.authService.login(credentials).subscribe({
      next: (res) => {
        localStorage.setItem('token', res.token);
        localStorage.setItem('rol', res.rol);
        localStorage.setItem('usuarioId', res.usuarioId);

        // Redirección según rol
        if (res.rol === 'tutor') {
          this.router.navigate(['/documentos']);
        } else {
          this.router.navigate(['/documentos']);
        }
      },
      error: () => {
        this.errorMessage = 'Credenciales inválidas. Intenta nuevamente.';
      }
    });
  }
}



  cerrar(): void {
    this.router.navigate(['/inicio']);
  }
}
