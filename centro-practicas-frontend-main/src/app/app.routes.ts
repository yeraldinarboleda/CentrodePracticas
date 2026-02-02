import { Routes } from '@angular/router';

import { AuthGuard } from './core/guards/auth.guard';

// Importaciones de componentes standalone
import { HomeComponent } from './pages/home/home.component';
import { NosotrosComponent } from './pages/nosotros/nosotros.component';
import { ProyectosComponent } from './pages/proyectos/proyectos.component';
import { LoginComponent } from './pages/login/login.component';
import { DocumentosComponent } from './pages/documentos/documentos.component';
import { RegisterComponent } from './pages/register/register.component';
import { PostularComponent } from './pages/postular/postular.component';
import { StudentDashboardComponent } from './pages/student-dashboard/student-dashboard.component';
import { CertificadosComponent } from './pages/certificados/certificados.component';
import { RecuperarPasswordComponent } from './pages/recuperar-password/recuperar-password.component';


import { DashboardComponent } from  './pages/lms/dashboard/dashboard.component';
import { UploadDocumentsComponent } from './pages/lms/upload-documents/upload-documents.component';
import { ListDocumentsComponent } from './pages/lms/list-documents/list-documents.component';


export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'nosotros', component: NosotrosComponent },
  { path: 'proyectos', component: ProyectosComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'postular', component: PostularComponent },
  { path: 'student-dashboard', component: StudentDashboardComponent }, // Ruta corregida
  { path: 'certificados', component: CertificadosComponent },
  { path: 'recuperar', component: RecuperarPasswordComponent },
  {
    path: 'documentos',
    component: DocumentosComponent,
    canActivate: [AuthGuard],
    data: { roles: ['estudiante', 'tutor'] }
  },

  // Rutas para el LMS
  {
  path: 'lms',
  component: DashboardComponent,
  children: [
    { path: 'upload', component: UploadDocumentsComponent },
    { path: 'documents', component: ListDocumentsComponent },
    { path: '', redirectTo: 'upload', pathMatch: 'full' }
  ]
},

  { path: '**', redirectTo: '', pathMatch: 'full' } // redirección por si alguien escribe una ruta inválida
  
];
