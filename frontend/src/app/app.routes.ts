import { Routes } from '@angular/router';
import {Login} from './pages/login/login';
import {Dashboard} from './pages/dashboard/dashboard';
import {RolesComponent} from './pages/roles/roles';
import {CoursesComponent} from './pages/courses/courses';
import {Institutions} from './pages/institutions/institutions';
import {Certificate} from './pages/certificate/certificate';
import {AddCertificate} from './pages/certificate/add-certificate/add-certificate';
import {ViewCertificate} from './pages/certificate/view-certificate/view-certificate';


export const routes: Routes = [

  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'dashboard',
    component: Dashboard,
    children: [
      {
        path: 'roles',
        component:RolesComponent
      },
      {
        path: 'courses',
        component:CoursesComponent
      },
      {
        path: 'institutions',
        component:Institutions
      },
      {
        path:'certificate',
        component:Certificate,
      },
      {
        path: 'certificate/add',
        component: AddCertificate
      },
      {
        path: 'certificate/:id',
        component: ViewCertificate
      }
    ]
  },


];
