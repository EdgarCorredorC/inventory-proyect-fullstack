import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormGroupDirective } from '@angular/forms';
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
  productos: Producto[] = [];
  loadingProductos: boolean = true;

  ngOnInit(): void {
    this.initForm();
    this.cargarProductos();
  }

  private initForm(): void {
    this.movimientoForm = this.fb.group({
      productId: ['', [Validators.required]],
      quantity: ['', [Validators.required, Validators.min(1)]],
      type: ['', [Validators.required]]
    });
  }

  private cargarProductos(): void {
    this.inventarioService.getInventario().subscribe({
      next: (data) => {
        this.productos = data;
        this.loadingProductos = false;
      },
      error: (err) => {
        console.error('Error al cargar catálogo de productos', err);
        this.loadingProductos = false;
      }
    });
  }

  onSubmit(formDirective: FormGroupDirective): void {
    if (this.movimientoForm.valid) {
      this.inventarioService.registrarMovimiento(this.movimientoForm.value).subscribe({
        next: (response) => {
          alert(`${response.mensaje}\nProducto: ${response.producto}\nNuevo Stock: ${response.stockActualizado}`);
          
          //Restablece el estado visual de los campos en Angular Material
          formDirective.resetForm(); 
          this.movimientoForm.reset({ productId: '', quantity: '', type: '' });
          this.cargarProductos(); 
        },
        error: (err) => {
          console.error('Error al registrar movimiento', err);
          // Captura el mensaje de error de .NET
          const mensajeError = err.error?.mensaje || 'Ocurrió un error en el servidor.';
          alert(`Error: ${mensajeError}`);
        }
      });
    }
  }
}
