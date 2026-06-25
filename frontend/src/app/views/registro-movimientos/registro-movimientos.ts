import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, FormControl, Validators, FormGroupDirective } from '@angular/forms';
import { InventarioService, Producto } from '../../core/services/inventario';

// Importaciones de Angular Material para el Formulario
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatButtonToggleModule } from '@angular/material/button-toggle';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-registro-datos',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatButtonToggleModule,
    MatIconModule
  ],
  templateUrl: './registro-movimientos.html',
  styleUrls: ['./registro-movimientos.css']
})
export class RegistroMovimientos implements OnInit {
  private fb = inject(FormBuilder);
  private inventarioService = inject(InventarioService);

  movimientoForm!: FormGroup;
  
  // Control independiente para la barra de búsqueda del selector
  filtroCtrl = new FormControl('');
  
  productos: Producto[] = [];
  
  // Arreglo intermedio que se mostrará en la interfaz filtrada
  productosFiltrados: Producto[] = [];
  
  loadingProductos: boolean = true;

  ngOnInit(): void {
    this.initForm();
    this.cargarProductos();
    this.initFiltro(); // Inicializa el escuchador de búsqueda
  }

  private initForm(): void {
    this.movimientoForm = this.fb.group({
      productId: ['', [Validators.required]],
      quantity: ['', [Validators.required, Validators.min(1)]],
      type: ['', [Validators.required]]
    });
  }

  // Escucha lo que se escribe en el buscador y filtra el arreglo principal
  private initFiltro(): void {
    this.filtroCtrl.valueChanges.subscribe(valor => {
      const textoBuscado = (valor || '').toLowerCase().trim();
      
      if (!textoBuscado) {
        this.productosFiltrados = [...this.productos];
        return;
      }

      this.productosFiltrados = this.productos.filter(prod => 
        prod.nameproduct.toLowerCase().includes(textoBuscado)
      );
    });
  }

  private cargarProductos(): void {
    this.loadingProductos = true;
    this.inventarioService.getProductosParaSelector().subscribe({
      next: (response) => {
        this.productos = response; 
        this.productosFiltrados = response; // Inicialmente los filtrados son todos los productos
        this.loadingProductos = false; 
      },
      error: (err) => {
        console.error('Error al cargar productos en el formulario de movimientos', err);
        this.loadingProductos = false;
      }
    });
  }

  onSubmit(formDirective: FormGroupDirective): void {
    if (this.movimientoForm.valid) {
      this.inventarioService.registrarMovimiento(this.movimientoForm.value).subscribe({
        next: (response) => {
          alert(`${response.mensaje}\nProducto: ${response.producto}\nNuevo Stock: ${response.stockActualizado}`);
          
          formDirective.resetForm(); 
          this.movimientoForm.reset({ productId: '', quantity: '', type: '' });
          this.filtroCtrl.setValue(''); // Limpia el buscador al guardar
          this.cargarProductos(); 
        },
        error: (err) => {
          console.error('Error al registrar movimiento', err);
          const mensajeError = err.error?.mensaje || 'Ocurrió un error en el servidor.';
          alert(`Error: ${mensajeError}`);
        }
      });
    }
  }
}
