import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { UsuarioRegister } from '../../models/usuario/usuario-register.model';
import { LoginCredentials } from '../../models/usuario/login-credentials.model';
import { LoginResponse } from '../../models/usuario/login-response.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5000/api';

  constructor(private http: HttpClient) {}

  /**
   * Registra un nuevo usuario
   */
  register(data: any) {
  return this.http.post(`${this.apiUrl}/usuarios`, data);
}


  /**
   * Inicia sesión de usuario
   */

  login(credentials: LoginCredentials): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      `${this.apiUrl}/autenticacion/login`,
      credentials
    );
  }

}

