import { Component, OnInit, inject, ViewChild, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { InventarioService, Producto } from '../../core/services/inventario';

// Importaciones de Angular Material para Tablas y Spinner
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { MatSortModule, MatSort } from '@angular/material/sort';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-consulta-datos',
  standalone: true,
  imports: [
    CommonModule,
    MatTableModule,
    MatSortModule,
    MatProgressSpinnerModule,
    MatCardModule
  ],
  templateUrl: './consulta-inventario.html',
  styleUrls: ['./consulta-inventario.css']
})
export class ConsultaInventario implements OnInit {
  private inventarioService = inject(InventarioService);

  // Columnas que se mostrarán en la tabla HTML
  //displayedColumns: string[] = ['idproduct', 'nameproduct', 'stockproduct'];
  displayedColumns: string[] = ['nameproduct', 'stockproduct'];
  dataSource = new MatTableDataSource<Producto>([]);
  loading: boolean = true;

  @ViewChild(MatSort) sort!: MatSort;

  ngOnInit(): void {
    this.cargarInventario();
  }

  cargarInventario(): void {
    this.inventarioService.getInventario().subscribe({
      next: (data) => {
        // 1. Se asignan los datos al origen de la tabla
        this.dataSource.data = data;
        this.loading = false; // Se apaga el spinner para que se renderice la tabla en el HTML

        // 2. Se usa 'setTimeout' para dar tiempo a que Angular dibuje la tabla en el DOM
        setTimeout(() => {
          if (this.sort) {
            // No se limpia el ordenamiento desde el código
            this.sort.disableClear = true; 
            // valores por defecto
            this.sort.active = 'nameproduct';
            this.sort.direction = 'asc';
            
            // Vinculación del ordenamiento al dataSource
            this.dataSource.sort = this.sort;
            
            // Ordenamiento inicial
            this.sort.sortChange.emit({ active: 'nameproduct', direction: 'asc' });
          }
        });
      },
      error: (err) => {
        console.error('Error al cargar el inventario', err);
        this.loading = false;
        alert('No se pudo cargar la información del inventario.');
      }
    });
  }
}
