import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Producto {
  idproduct: number;
  nameproduct: string;
  stockproduct: number;
}

export interface MovimientoRequest {
  productId: number;
  quantity: number;
  type: 'Entry' | 'Exit';
}

@Injectable({
  providedIn: 'root'
})
export class InventarioService {
  private http = inject(HttpClient);
  private apiUrl = `${API_BASE_URL}/productos/inventario`;
  private apiMovimientoUrl = `${API_BASE_URL}/productos/movimiento`;

  getInventario(): Observable<Producto[]> {
    return this.http.get<Producto[]>(this.apiUrl);
  }

  registrarMovimiento(movimiento: MovimientoRequest): Observable<any> {
    return this.http.post<any>(this.apiMovimientoUrl, movimiento);
  }
}
