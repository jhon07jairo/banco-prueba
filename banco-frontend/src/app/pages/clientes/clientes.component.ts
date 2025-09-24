import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { BancoService, ClienteDto, ClienteUpdateDto } from '../../services/banco.service';

@Component({
  selector: 'app-clientes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './clientes.component.html',
  styleUrls: ['./clientes.component.css']
})
export class ClientesComponent {
  form: FormGroup;
  clientes: ClienteDto[] = [];
  error?: any;
  toastMessage: string | null = null;
  toastType: 'success' | 'error' = 'success';
  editandoId?: string;   // 👈 para saber si estamos editando o creando

  constructor(private fb: FormBuilder, private api: BancoService) {
    this.form = this.fb.group({
      persona: this.fb.group({
        nombre: ['', Validators.required],
        genero: ['', Validators.required],
        edad: [0, [Validators.required, Validators.min(18)]],
        identificacion: ['', Validators.required],
        direccion: ['', Validators.required],
        telefono: ['', Validators.required],
      }),
      clienteId: ['', Validators.required],
      contrasena: ['', [Validators.required, Validators.minLength(4)]],
      estado: [true] // 👈 necesario para update
    });
  }

  ngOnInit() {
    this.cargarClientes();
  }

  crearCliente() {
    this.error = undefined;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    // si estamos editando, llamamos al update
    if (this.editandoId) {
      const dto: ClienteUpdateDto = {
        persona: this.form.value.persona!,
        estado: this.form.value.estado ?? true
      };

      this.api.actualizarCliente(this.editandoId, dto).subscribe({
        next: () => {
          this.form.reset();
          this.editandoId = undefined;
          this.cargarClientes();
          this.showToast('Cliente actualizado ✅', 'success');
        },
        error: () => this.showToast('Error al actualizar ❌', 'error')
      });
    }
    else {
      // creación normal
      this.api.crearCliente(this.form.value as any).subscribe({
        next: () => {
          this.form.reset();
          this.cargarClientes();
          this.showToast('Cliente creado correctamente ✅', 'success');
        },
        error: () => this.showToast('Error al crear cliente ❌', 'error')
      });
    }
  }

  cargarClientes() {
    this.api.obtenerClientes().subscribe({
      next: r => this.clientes = r,
      error: e => this.error = e?.error ?? e
    });
  }

  editarCliente(c: any) {
    this.editandoId = c.id;   // guardamos el id para PUT
    this.form.patchValue({
      persona: c.persona,
      clienteId: c.clienteId,
      estado: c.estado
      // 👈 ojo: no rellenamos contraseña porque viene encriptada
    });
  }

  eliminarCliente(id: string) {
    this.api.eliminarCliente(id).subscribe({
      next: () => {
        this.showToast('Cliente eliminado ✅', 'error');
        this.cargarClientes();
      },
      error: () => this.showToast('Error al eliminar ❌', 'error')
    });
  }

  showToast(message: string, type: 'success' | 'error' = 'success') {
    this.toastMessage = message;
    this.toastType = type;
    setTimeout(() => this.toastMessage = null, 3000);
  }
}