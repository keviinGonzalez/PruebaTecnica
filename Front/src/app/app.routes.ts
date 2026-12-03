import { Routes } from '@angular/router';
import { PacienteComponent } from './features/pacientes/paciente-component/paciente-component';

export const routes: Routes = [
    { path: 'pacientes', component: PacienteComponent },
    { path: '', redirectTo: 'pacientes', pathMatch: 'full' },
    { path: '**', redirectTo: 'pacientes' }
];
