export interface Paciente {
  id: number;
  tipoDoc: number;
  numeroDoc: string;
  nombre: string;
  fechaNac: string | Date;
  correo: string;
  genero: number;
  direccion: string;
  celular?: string | null;
  activo: boolean;
}

export interface CreatePacienteDto {
  tipoDoc: number;
  numeroDoc: string;
  nombre: string;
  fechaNac: string;
  correo: string;
  genero: number;
  direccion: string;
  celular?: string | null;
}

export interface UpdatePacienteDto extends CreatePacienteDto {
  activo: boolean;
}

export interface ApiMensajeResponse {
  id?: number;
  mensaje: string;
}

export interface Catalogo {
  id: number;
  descripcion: string;
}
