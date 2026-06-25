import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private http = inject(HttpClient);
  private apiUrl = `${API_BASE_URL}/auth/login`; 

  login(credentials: { user: string; pass: string }): Observable<any> {
    return this.http.post<any>(this.apiUrl, credentials).pipe(
      tap(response => {
        if (response && (response.token || response.Token)) {
          localStorage.setItem('jwt_token', response.token || response.Token);
        }
        // Se guarda el objeto user que contiene el rol en formato texto JSON
        if (response && response.user) {
          localStorage.setItem('user_data', JSON.stringify(response.user));
        }
      })
    );
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('jwt_token');
  }

  // NUEVO: Función para comprobar si el usuario tiene uno de los roles permitidos
  hasRole(allowedRoles: string[]): boolean {
    const userData = localStorage.getItem('user_data');
    if (!userData) return false;

    try {
      const user = JSON.parse(userData);
      // Retorna true si el rol del usuario está dentro de la lista de permitidos
      return allowedRoles.includes(user.role);
    } catch (e) {
      return false;
    }
  }

  logout(): void {
    localStorage.removeItem('jwt_token');
    // Limpieza datos del usuario al salir
    localStorage.removeItem('user_data');
  }
}
