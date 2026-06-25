import { Component, OnInit, inject, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InventarioService, Producto } from '../../core/services/inventario';

// Importaciones de Angular Material para Tablas, Spinner y Botones de control
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatSortModule, MatSort } from '@angular/material/sort';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-consulta-datos',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatSortModule,
    MatProgressSpinnerModule,
    MatCardModule,
    MatButtonModule, // Necesario para los nuevos botones de paginación
    MatIconModule    // Necesario para las flechas visuales indicadoras
  ],
  templateUrl: './consulta-inventario.html',
  styleUrls: ['./consulta-inventario.css']
})
export class ConsultaInventario implements OnInit {
  private inventarioService = inject(InventarioService);

  displayedColumns: string[] = ['nameproduct', 'stockproduct'];
  dataSource = new MatTableDataSource<Producto>([]);
  loading: boolean = true;

  // Variables de estado para el control de la paginación del servidor
  paginaActual: number = 1;
  totalPaginas: number = 1;
  tieneAnterior: boolean = false;
  tieneSiguiente: boolean = false;

  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.cargarInventario(this.paginaActual);
  }

  // Refactorización Senior: Recibe la página deseada y actualiza el estado de la vista
  cargarInventario(page: number): void {
    this.loading = true; // Enciende el spinner visual antes de la petición de red
    
    this.inventarioService.getInventario(page).subscribe({
      next: (response) => {
        // 1. Desempaquetamos la lista de productos embebida en la propiedad 'resultados'
        this.dataSource.data = response.resultados;
        
        // 2. Sincronizamos las variables de control del Front con la metadata real del Back
        this.paginaActual = response.paginaActual;
        this.totalPaginas = response.totalPaginas;
        this.tieneAnterior = response.tienePaginaAnterior;
        this.tieneSiguiente = response.tienePaginaSiguiente;

        this.loading = false; // Se apaga el spinner para renderizar los datos recibidos

        // 3. Vinculación y configuración del ordenamiento local en el DOM
        setTimeout(() => {
          if (this.sort) {
            this.sort.disableClear = true; 
            this.sort.active = 'nameproduct';
            this.sort.direction = 'asc';
            this.dataSource.sort = this.sort;
            this.sort.sortChange.emit({ active: 'nameproduct', direction: 'asc' });
          }
        });
      },
      error: (err) => {
        console.error('Error al cargar el inventario paginado', err);
        this.loading = false;
        alert('No se pudo cargar la información del inventario.');
      }
    });
  }

  // Métodos de navegación asíncronos controlados de forma reactiva
  cambiarPagina(nuevaPagina: number): void {
    if (nuevaPagina >= 1 && nuevaPagina <= this.totalPaginas) {
      this.cargarInventario(nuevaPagina);
    }
  }
}
