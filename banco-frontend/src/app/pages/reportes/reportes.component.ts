import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { BancoService, ReporteDto } from '../../services/banco.service';

@Component({
  selector: 'app-reportes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './reportes.component.html',
  styleUrls: ['./reportes.component.css']
})
export class ReportesComponent {
  form!: ReturnType<FormBuilder['group']>;
  
  // 👇 propiedades que se usan en el HTML
  reporte?: ReporteDto;
  error?: any;

  constructor(private fb: FormBuilder, private api: BancoService) {
    this.form = this.fb.group({
      clienteId: ['', Validators.required],
      desdeUtc: ['', Validators.required],
      hastaUtc: ['', Validators.required]
    });
  }

  consultar() {
    this.reporte = this.error = undefined;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { clienteId, desdeUtc, hastaUtc } = this.form.value;

    this.api.reporte(clienteId!, desdeUtc!, hastaUtc!).subscribe({
      next: r => this.reporte = r,
      error: e => this.error = e?.error ?? e
    });
  }

  descargarPdf() {
    if (this.form.invalid) return;

    const { clienteId, desdeUtc, hastaUtc } = this.form.value;

    this.api.reportePdf(clienteId!, desdeUtc!, hastaUtc!).subscribe({
      next: r => {
        // Generar un link temporal para descargar el archivo
        const link = document.createElement('a');
        link.href = 'data:application/pdf;base64,' + r.base64;
        link.download = `reporte_${clienteId}_${desdeUtc}_${hastaUtc}.pdf`;
        link.click();
      },
      error: e => this.error = e?.error ?? e
    });
  }
}
