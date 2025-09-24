import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

// --- DTOs (puedes moverlos a un archivo models.ts si quieres) ---
export interface PersonaDto {
  nombre: string;
  genero: string;
  edad: number;
  identificacion: string;
  direccion: string;
  telefono: string;
}

export interface ClienteCreateDto {
  persona: PersonaDto;
  clienteId: string;
  contrasena: string;
}

export interface ClienteDto {
  id: string;
  clienteId: string;
  estado: boolean;
  persona: PersonaDto;
}

export interface ClienteUpdateDto {
  persona: {
    nombre: string;
    genero: string;
    edad: number;
    identificacion: string;
    direccion: string;
    telefono: string;
  };
  estado: boolean;
}

export interface CuentaCreateDto {
  numeroCuenta: string;
  tipo: string;
  saldoInicial: number;
  estado: boolean;
  clienteId: string;
}

export interface CuentaDto extends CuentaCreateDto {
  id: string;
}

export interface MovimientoCreateDto {
  numeroCuenta: string;
  tipoMovimiento: string;   // "Depósito" | "Retiro"
  valor: number;
  fechaUtc?: string;        // ISO string
}

export interface MovimientoDto {
  id: string;
  fecha: string;
  tipoMovimiento: string;
  valor: number;
  saldoDisponible: number;
  numeroCuenta: string;
}

export interface ReporteDto {
  cliente: string;
  desdeUtc: string;
  hastaUtc: string;
  cuentas: Array<{
    numeroCuenta: string;
    tipo: string;
    saldoInicial: number;
    totalCreditos: number;
    totalDebitos: number;
    saldoDisponible: number;
  }>;
}

@Injectable({ providedIn: 'root' })
export class BancoService {
  // 🔹 Ajusta según tu backend
  // Si usas proxy.conf.json, deja "/api"
  // Si no, pon "https://localhost:7292/api"
  private base = '/api';

  constructor(private http: HttpClient) {}

  // ---- Clientes ----
  crearCliente(body: ClienteCreateDto): Observable<ClienteDto> {
    return this.http.post<ClienteDto>(`${this.base}/clientes`, body);
  }

  // ---- Cuentas ----
  crearCuenta(body: CuentaCreateDto): Observable<CuentaDto> {
    return this.http.post<CuentaDto>(`${this.base}/cuentas`, body);
  }

  obtenerCuentas(): Observable<CuentaDto[]> {
  return this.http.get<CuentaDto[]>(`${this.base}/cuentas`);
}

  // ---- Movimientos ----
  registrarMovimiento(body: MovimientoCreateDto): Observable<MovimientoDto> {
    return this.http.post<MovimientoDto>(`${this.base}/movimientos`, body);
  }

  // ---- Reportes ----
  reporte(clienteId: string, desdeUtc: string, hastaUtc: string): Observable<ReporteDto> {
    const params = new HttpParams()
      .set('clienteId', clienteId)
      .set('desdeUtc', desdeUtc)
      .set('hastaUtc', hastaUtc);
    return this.http.get<ReporteDto>(`${this.base}/reportes`, { params });
  }

  reportePdf(clienteId: string, desdeUtc: string, hastaUtc: string): Observable<{ base64: string }> {
    const params = new HttpParams()
      .set('clienteId', clienteId)
      .set('desdeUtc', desdeUtc)
      .set('hastaUtc', hastaUtc);
    return this.http.get<{ base64: string }>(`${this.base}/reportes/pdf`, { params });
  }

  // ---- Obtener clientes ----
  obtenerClientes(): Observable<ClienteDto[]> {
    return this.http.get<ClienteDto[]>(`${this.base}/clientes`);
  }
  actualizarCliente(id: string, body: ClienteUpdateDto): Observable<ClienteDto> {
    return this.http.put<ClienteDto>(`${this.base}/clientes/${id}`, body);
  }

  eliminarCliente(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/clientes/${id}`);
  }

  // ---- Cuentas ----
actualizarCuenta(id: string, body: { tipo: string; saldoInicial: number; estado: boolean }) {
  return this.http.put(`${this.base}/cuentas/${id}`, body);
}

eliminarCuenta(id: string) {
  return this.http.delete(`${this.base}/cuentas/${id}`);
}

// ---- Movimientos ----
obtenerMovimientos(): Observable<MovimientoDto[]> {
  return this.http.get<MovimientoDto[]>(`${this.base}/movimientos`);
}


}
