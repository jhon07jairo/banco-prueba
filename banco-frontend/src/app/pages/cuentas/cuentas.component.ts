import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, Validators, FormGroup, FormControl, ReactiveFormsModule } from '@angular/forms';
import { BancoService, CuentaDto, CuentaCreateDto, ClienteDto } from '../../services/banco.service';

@Component({
  selector: 'app-cuentas',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './cuentas.component.html',
  styleUrls: ['./cuentas.component.css']
})
export class CuentasComponent implements OnInit {
  // ✅ Tipado estricto del formulario
  form: FormGroup<{
    numeroCuenta: FormControl<string>;
    tipo: FormControl<string>;
    saldoInicial: FormControl<number>;
    estado: FormControl<boolean>;
    clienteId: FormControl<string>;
  }>;

  cuentas: CuentaDto[] = [];
  clientes: ClienteDto[] = [];
  toasts: { message: string; type: 'success' | 'error' }[] = [];
  editingId: string | null = null; // 👈 para saber si estamos editando

  constructor(private fb: FormBuilder, private api: BancoService) {
    this.form = this.fb.group({
      numeroCuenta: this.fb.control('', { nonNullable: true, validators: [Validators.required] }),
      tipo: this.fb.control('', { nonNullable: true, validators: [Validators.required] }),
      saldoInicial: this.fb.control(0, { nonNullable: true, validators: [Validators.required, Validators.min(0)] }),
      estado: this.fb.control(true, { nonNullable: true }),
      clienteId: this.fb.control('', { nonNullable: true, validators: [Validators.required] })
    });
  }

  ngOnInit() {
    this.cargarCuentas();
    this.cargarClientes();
  }

  // 🔹 Crear cuenta
  crearCuenta() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const dto: CuentaCreateDto = this.form.getRawValue();

    this.api.crearCuenta(dto).subscribe({
      next: () => {
        this.showToast('Cuenta creada ✅', 'success');
        this.form.reset({ saldoInicial: 0, estado: true });
        this.cargarCuentas();
      },
      error: () => this.showToast('Error al crear cuenta ❌', 'error')
    });
  }

  // 🔹 Cargar cuentas
  cargarCuentas() {
    this.api.obtenerCuentas().subscribe({
      next: r => (this.cuentas = r),
      error: () => this.showToast('Error al cargar cuentas ❌', 'error')
    });
  }

  // 🔹 Cargar clientes para el <select>
  cargarClientes() {
    this.api.obtenerClientes().subscribe({
      next: r => (this.clientes = r),
      error: () => this.showToast('Error al cargar clientes ❌', 'error')
    });
  }

  // 🔹 Editar cuenta
  editarCuenta(c: CuentaDto) {
    this.form.patchValue({
      numeroCuenta: c.numeroCuenta,
      tipo: c.tipo,
      saldoInicial: c.saldoInicial,
      estado: c.estado,
      clienteId: c.clienteId
    });

    this.editingId = c.id;
  }

  // 🔹 Guardar edición
  guardarEdicion() {
    if (!this.editingId) return;

    const dto = {
      tipo: this.form.value.tipo!,
      saldoInicial: this.form.value.saldoInicial!,
      estado: this.form.value.estado!
    };

    this.api.actualizarCuenta(this.editingId, dto).subscribe({
      next: () => {
        this.showToast('Cuenta actualizada ✅', 'success');
        this.editingId = null;
        this.form.reset({ saldoInicial: 0, estado: true });
        this.cargarCuentas();
      },
      error: () => this.showToast('Error al actualizar ❌', 'error')
    });
  }

  // 🔹 Eliminar cuenta
  eliminarCuenta(id: string) {
    this.api.eliminarCuenta(id).subscribe({
      next: () => {
        this.showToast('Cuenta eliminada ✅', 'error');
        this.cargarCuentas();
      },
      error: () => this.showToast('Error al eliminar ❌', 'error')
    });
  }

  // 🔹 Toast reutilizable
  showToast(message: string, type: 'success' | 'error') {
    this.toasts.push({ message, type });
    setTimeout(() => this.toasts.shift(), 3000);
  }
}
