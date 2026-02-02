import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, NonNullableFormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { UsuarioRegister } from '../../models/usuario/usuario-register.model';
import { LoginCredentials } from '../../models/usuario/login-credentials.model';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent {
  registerForm: FormGroup;
  showPassword: boolean = false;
  errorMessage: string | null = null;

  constructor(
    private fb: NonNullableFormBuilder,
    private router: Router,
    private authService: AuthService
  ) {
    this.registerForm = this.fb.group({
      nombre: ['', Validators.required],
      correo: ['', [Validators.required, Validators.email]],
      contraseña: ['', Validators.required],
      lugarProcedencia: ['', Validators.required],
      lugarResidencia: ['', Validators.required],
      institucionEducativa: ['', Validators.required]
    });
  }

  togglePassword(): void {
    this.showPassword = !this.showPassword;
  }

  cerrar(): void {
    this.router.navigate(['/inicio']);
  }

  irAlLogin(): void {
    this.router.navigate(['/login']);
  }

  onSubmit(): void {
  this.errorMessage = null;

  if (this.registerForm.valid) {

    const data = {
      nombre: this.registerForm.value.nombre,
      correo: this.registerForm.value.correo,
      contraseña: this.registerForm.value.contraseña,
      rol: "estudiante",
      lugarProcedencia: this.registerForm.value.lugarProcedencia,
      lugarResidencia: this.registerForm.value.lugarResidencia,
      institucionEducativa: this.registerForm.value.institucionEducativa
    };

    this.authService.register(data).subscribe({
      next: () => {
        const credentials = {
          correo: data.correo,
          contraseña: data.contraseña
        };

        this.authService.login(credentials).subscribe({
          next: (res) => {
            localStorage.setItem('token', res.token);
            this.router.navigate(['/dashboard']);
          },
          error: () => {
            this.errorMessage = 'Hubo un error al iniciar sesión automáticamente.';
          }
        });
      },
      error: () => {
        this.errorMessage = 'No se pudo registrar. Intenta nuevamente.';
      }
    });
  }
}

}
