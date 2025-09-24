import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { BancoService, MovimientoDto, MovimientoCreateDto } from '../../services/banco.service';

@Component({
  selector: 'app-movimientos',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './movimientos.component.html',
  styleUrls: ['./movimientos.component.css']
})
export class MovimientosComponent implements OnInit {
  form: FormGroup;
  movimientos: MovimientoDto[] = [];
  toasts: { message: string; type: 'success' | 'error' }[] = [];

  constructor(private fb: FormBuilder, private api: BancoService) {
    this.form = this.fb.group({
      numeroCuenta: ['', Validators.required],
      tipoMovimiento: ['', Validators.required], // "Depósito" | "Retiro"
      valor: [0, [Validators.required, Validators.min(1)]],
      fechaUtc: [null]  // 👈 Angular pone null por defecto
    });
  }

  ngOnInit() {
    this.cargarMovimientos();
  }

  registrarMovimiento() {
  if (this.form.invalid) {
    this.form.markAllAsTouched();
    return;
  }

  const raw = this.form.getRawValue();

  const dto: MovimientoCreateDto = {
    ...raw,
    valor: Math.abs(raw.valor),   // siempre positivo
    fechaUtc: raw.fechaUtc ?? undefined
  };

  this.api.registrarMovimiento(dto).subscribe({
    next: () => {
      this.showToast('Movimiento registrado ✅', 'success');
      this.form.reset({ valor: 0 });
      this.cargarMovimientos();
    },
    error: (e) => {
      // 🔹 Mostrar mensaje exacto del backend (BusinessException)
      const msg = e?.error?.detail || e?.error?.message || e?.error || 'Error al registrar movimiento ❌';
      this.showToast(msg, 'error');
    }
  });
}



  // 🔹 Cargar movimientos
  cargarMovimientos() {
    // Si tu backend tiene un GET general:
    this.api.obtenerMovimientos().subscribe({
      next: (r) => (this.movimientos = r),
      error: () => this.showToast('Error al cargar movimientos ❌', 'error')
    });
  }

  // 🔹 Toast reutilizable
  showToast(message: string, type: 'success' | 'error') {
    this.toasts.push({ message, type });
    setTimeout(() => this.toasts.shift(), 3000);
  }
}
