import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth-guard';
import { loginGuard } from './core/guards/login-guard';

export const routes: Routes = [
  { 
    path: 'login', 
    canActivate: [loginGuard], 
    loadComponent: () => import('./views/login/login').then(m => m.Login) 
  },
  { 
    path: 'consulta', 
    canActivate: [authGuard], 
    loadComponent: () => import('./views/consulta-inventario/consulta-inventario').then(m => m.ConsultaInventario) 
  },
  { 
    path: 'registro', 
    canActivate: [authGuard], 
    loadComponent: () => import('./views/registro-movimientos/registro-movimientos').then(m => m.RegistroMovimientos) 
  },
  { 
    path: 'creacion', 
    canActivate: [authGuard], 
    data: { expectedRoles: ['Super Admin', 'Admin'] },
    loadComponent: () => import('./views/creacion-inventario/creacion-inventario').then(m => m.CreacionInventario)
  },
  { 
    path: '', 
    pathMatch: 'full',
    redirectTo: 'consulta' 
  },
  { path: '**', redirectTo: 'consulta' } 
];
