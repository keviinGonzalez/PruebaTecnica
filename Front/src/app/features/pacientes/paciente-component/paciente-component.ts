import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';

// PrimeNG 19
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { AvatarModule } from 'primeng/avatar';
import { TooltipModule } from 'primeng/tooltip';
import { SelectButtonModule } from 'primeng/selectbutton';
import { ConfirmationService, MessageService } from 'primeng/api';
import { Paciente, Catalogo, ApiMensajeResponse } from '../../../core/models/paciente.model';
import { PacienteService } from '../../../core/services/paciente.service';


@Component({
  selector: 'app-pacientes',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    TableModule,
    ButtonModule,
    DialogModule,
    InputTextModule,
    SelectModule,
    DatePickerModule,
    ToggleSwitchModule,
    TagModule,
    ToastModule,
    ConfirmDialogModule,
    IconFieldModule,
    InputIconModule,
    AvatarModule,
    TooltipModule,
    SelectButtonModule
  ],
  templateUrl: './paciente-component.html',
  styleUrl: './paciente-component.css'
})
export class PacienteComponent implements OnInit {
  private fb = inject(FormBuilder);
  private pacienteService = inject(PacienteService);
  private messageService = inject(MessageService);
  private confirmationService = inject(ConfirmationService);

  pacientes: Paciente[] = [];
  pacientesFiltrados: Paciente[] = [];
  cargando = false;
  guardando = false;
  mostrarDialogo = false;
  esEdicion = false;
  idSeleccionado: number | null = null;
  fechaMaxima = new Date();

  filtroEstado = 'todos';
  opcionesEstado = [
    { label: 'Todos', value: 'todos' },
    { label: 'Activos', value: 'activos' },
    { label: 'Inactivos', value: 'inactivos' }
  ];

  tiposDocumento: Catalogo[] = [
    { id: 1, descripcion: 'Cédula de Ciudadanía' },
    { id: 2, descripcion: 'Tarjeta de Identidad' },
    { id: 3, descripcion: 'Cédula de Extranjería' },
    { id: 4, descripcion: 'Registro Civil' },
    { id: 5, descripcion: 'Pasaporte' },
    { id: 6, descripcion: 'PPT' }
  ];

  generos: Catalogo[] = [
    { id: 1, descripcion: 'Masculino' },
    { id: 2, descripcion: 'Femenino' },
    { id: 3, descripcion: 'Otro' }
  ];

  form: FormGroup = this.fb.group({
    tipoDoc: [1, Validators.required],
    numeroDoc: ['', [Validators.required, Validators.maxLength(20)]],
    nombre: ['', [Validators.required, Validators.maxLength(100)]],
    fechaNac: [null, Validators.required],
    correo: ['', [Validators.required, Validators.email, Validators.maxLength(100)]],
    genero: [1, Validators.required],
    direccion: ['', [Validators.required, Validators.maxLength(100)]],
    celular: ['', Validators.maxLength(15)],
    activo: [true]
  });

  get totalActivos(): number {
    return this.pacientes.filter(p => p.activo).length;
  }

  get totalInactivos(): number {
    return this.pacientes.filter(p => !p.activo).length;
  }

  ngOnInit(): void {
    this.cargarPacientes();
  }

  cargarPacientes(): void {
    this.cargando = true;
    this.pacienteService.getAll().subscribe({
      next: (data) => {
        this.pacientes = data;
        this.aplicarFiltroEstado();
        this.cargando = false;
      },
      error: () => {
        this.cargando = false;
        this.messageService.add({
          severity: 'error',
          summary: 'Error de conexión',
          detail: 'No se pudo conectar con la API de pacientes.'
        });
      }
    });
  }

  aplicarFiltroEstado(): void {
    if (this.filtroEstado === 'activos') {
      this.pacientesFiltrados = this.pacientes.filter(p => p.activo);
    } else if (this.filtroEstado === 'inactivos') {
      this.pacientesFiltrados = this.pacientes.filter(p => !p.activo);
    } else {
      this.pacientesFiltrados = [...this.pacientes];
    }
  }

  abrirNuevo(): void {
    this.esEdicion = false;
    this.idSeleccionado = null;
    this.form.reset({
      tipoDoc: 1,
      genero: 1,
      activo: true
    });
    this.mostrarDialogo = true;
  }

  abrirEditar(paciente: Paciente): void {
    this.esEdicion = true;
    this.idSeleccionado = paciente.id;
    this.form.patchValue({
      ...paciente,
      fechaNac: new Date(paciente.fechaNac)
    });
    this.mostrarDialogo = true;
  }

  guardar(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.guardando = true;
    const raw = this.form.value;

    const payload = {
      ...raw,
      fechaNac: new Date(raw.fechaNac).toISOString(),
      celular: raw.celular?.trim() || null
    };

    const peticion$: Observable<ApiMensajeResponse> =
      this.esEdicion && this.idSeleccionado
        ? this.pacienteService.update(this.idSeleccionado, payload)
        : this.pacienteService.create(payload);

    peticion$.subscribe({
      next: (res) => {
        this.guardando = false;
        this.mostrarDialogo = false;
        this.messageService.add({
          severity: 'success',
          summary: 'Operación exitosa',
          detail: res.mensaje
        });
        this.cargarPacientes();
      },
      error: (err) => {
        this.guardando = false;
        const mensaje =
          err.error?.mensaje ||
          err.error?.title ||
          'Ocurrió un error al procesar la solicitud.';
        this.messageService.add({
          severity: 'error',
          summary: 'Atención',
          detail: mensaje
        });
      }
    });
  }

  confirmarEliminar(paciente: Paciente): void {
    this.confirmationService.confirm({
      message: `¿Está seguro de desactivar al paciente <b>${paciente.nombre}</b>?`,
      header: 'Confirmar desactivación',
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Sí, desactivar',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      rejectButtonStyleClass: 'p-button-text',
      accept: () => {
        this.pacienteService.delete(paciente.id).subscribe({
          next: () => {
            this.messageService.add({
              severity: 'success',
              summary: 'Desactivado',
              detail: 'Paciente desactivado correctamente.'
            });
            this.cargarPacientes();
          },
          error: (err) => {
            const mensaje = err.error?.mensaje || 'No se pudo desactivar el paciente.';
            this.messageService.add({
              severity: 'error',
              summary: 'Error',
              detail: mensaje
            });
          }
        });
      }
    });
  }

  obtenerDescripcionDoc(id: number): string {
    return this.tiposDocumento.find(t => t.id === id)?.descripcion ?? 'N/A';
  }

  obtenerDescripcionGenero(id: number): string {
    return this.generos.find(g => g.id === id)?.descripcion ?? 'N/A';
  }

  obtenerIniciales(nombre: string): string {
    return nombre
      .trim()
      .split(/\s+/)
      .slice(0, 2)
      .map(n => n[0])
      .join('')
      .toUpperCase();
  }

  campoInvalido(campo: string): boolean {
    const control = this.form.get(campo);
    return !!(control && control.invalid && (control.dirty || control.touched));
  }
}
