import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  ApiMensajeResponse,
  CreatePacienteDto,
  Paciente,
  UpdatePacienteDto
} from '../models/paciente.model';

@Injectable({
  providedIn: 'root'
})
export class PacienteService {
  private http = inject(HttpClient);
  private apiUrl = 'https://localhost:7279/api/pacientes'; // Ajusta el puerto de tu API

  getAll(): Observable<Paciente[]> {
    return this.http.get<Paciente[]>(this.apiUrl);
  }

  getById(id: number): Observable<Paciente> {
    return this.http.get<Paciente>(`${this.apiUrl}/${id}`);
  }

  create(dto: CreatePacienteDto): Observable<ApiMensajeResponse> {
    return this.http.post<ApiMensajeResponse>(this.apiUrl, dto);
  }

  update(id: number, dto: UpdatePacienteDto): Observable<ApiMensajeResponse> {
    return this.http.put<ApiMensajeResponse>(`${this.apiUrl}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
