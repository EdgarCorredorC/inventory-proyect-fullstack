import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // 1. Verificación de autenticación
  if (!authService.isAuthenticated()) {
    router.navigate(['/login']);
    return false;
  }

  // 2. Verificación de rol para la ruta
  const expectedRoles = route.data['expectedRoles'] as string[];

  // Si la ruta pide roles y el usuario NO los tiene, se bloquea
  if (expectedRoles && !authService.hasRole(expectedRoles)) {
    router.navigate(['/consulta']); // Redirección
    return false;
  }

  // Si pasa ambas pruebas, puede entrar
  return true;
};
