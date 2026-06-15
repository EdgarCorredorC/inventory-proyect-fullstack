import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { loginGuard } from './core/guards/login-guard';

export const routes: Routes = [
  { 
    path: 'login', 
    canActivate: [loginGuard], // Evita que un usuario ya logueado vuelva al login
    loadComponent: () => import('./views/login/login').then(m => m.Login) 
  },
  { 
    path: 'consulta', 
    canActivate: [authGuard], // Protege la ruta
    loadComponent: () => import('./views/consulta-inventario/consulta-inventario').then(m => m.ConsultaInventario) 
  },
  { 
    path: 'registro', 
    canActivate: [authGuard], // Protege la ruta
    loadComponent: () => import('./views/registro-movimientos/registro-movimientos').then(m => m.RegistroMovimientos) 
  },
  // Redirección inteligente de la ruta raíz (index)
  { 
    path: '', 
    pathMatch: 'full',
    redirectTo: 'consulta' // Si pasa el authGuard de la ruta destino, irá a consulta. Si no, el guard lo mandará a login.
  },
  { path: '**', redirectTo: 'consulta' } // Cualquier ruta desconocida va a consulta
];
