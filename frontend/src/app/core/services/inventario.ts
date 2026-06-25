import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';

export interface Producto {
  idproduct: number;
  nameproduct: string;
  stockproduct: number;
}

// Nueva interfaz Senior que mapea con precisión matemática la metadata del backend
export interface PaginatedResponse<T> {
  paginaActual: number;
  tamanoPagina: number;
  totalItems: number;
  totalPaginas: number;
  tienePaginaAnterior: boolean;
  tienePaginaSiguiente: boolean;
  resultados: T[];
}

export interface MovimientoRequest {
  productId: number;
  quantity: number;
  type: 'Entry' | 'Exit';
}

// Formato para crear el producto
export interface CrearProductoRequest {
  name: string;
  initialStock: number;
}

@Injectable({
  providedIn: 'root'
})
export class InventarioService {
  private http = inject(HttpClient);
  private apiUrl = `${API_BASE_URL}/productos/inventario`;
  private apiMovimientoUrl = `${API_BASE_URL}/productos/movimiento`;
  private apiCrearProductoUrl = `${API_BASE_URL}/productos`;
  private apiSelectorUrl = `${API_BASE_URL}/productos/selector`;

  // Inyección dinámica de Query Parameters para la paginación del servidor
  getInventario(page: number = 1): Observable<PaginatedResponse<Producto>> {
    const params = new HttpParams().set('page', page.toString());
    // Se realiza la petición HTTP GET adjuntando el parámetro '?page=X'
    return this.http.get<PaginatedResponse<Producto>>(this.apiUrl, { params });
  }

  registrarMovimiento(movimiento: MovimientoRequest): Observable<any> {
    return this.http.post<any>(this.apiMovimientoUrl, movimiento);
  }

  // Envía el JSON con el nuevo producto al backend
  crearProducto(producto: CrearProductoRequest): Observable<any> {
    return this.http.post<any>(this.apiCrearProductoUrl, producto);
  }
  // Consume la lista completa ordenada alfabéticamente
  getProductosParaSelector(): Observable<Producto[]> {
    return this.http.get<Producto[]>(this.apiSelectorUrl);
  }
}
