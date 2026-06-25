import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormGroupDirective } from '@angular/forms';
import { InventarioService } from '../../core/services/inventario';

// Importaciones de Angular Material para el Formulario
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-creacion-inventario',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './creacion-inventario.html',
  styleUrls: ['./creacion-inventario.css']
})
export class CreacionInventario implements OnInit {
  private fb = inject(FormBuilder);
  private inventarioService = inject(InventarioService);

  productoForm!: FormGroup;

  ngOnInit(): void {
    this.initForm();
  }

  private initForm(): void {
    this.productoForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(3)]],
      initialStock: ['', [Validators.required, Validators.min(0)]]
    });
  }

  onSubmit(formDirective: FormGroupDirective): void {
    if (this.productoForm.valid) {
      this.inventarioService.crearProducto(this.productoForm.value).subscribe({
        next: (response) => {
          // Ajuste del mensaje según respuesta del API
          const msg = response?.mensaje || 'Producto creado correctamente en el inventario.';
          alert(msg);
          
          // Restablece el estado visual del formulario en Angular Material
          formDirective.resetForm();
          this.productoForm.reset({ name: '', initialStock: '' });
        },
        error: (err) => {
          console.error('Error al crear el producto', err);
          const mensajeError = err.error?.mensaje || 'Ocurrió un error en el servidor al guardar el producto.';
          alert(`Error: ${mensajeError}`);
        }
      });
    }
  }
}
