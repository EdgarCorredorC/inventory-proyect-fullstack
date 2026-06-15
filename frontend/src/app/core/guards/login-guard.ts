import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth';

export const loginGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) {
    router.navigate(['/consulta']); // Consula como primera página al hacer login
    return false; // Bloquea el acceso a la pantalla de login
  }
  
  return true; // Si no está autenticado, permite ver la pantalla de login
};
