import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { IndexComponent } from './components/index/index.component';
import { HomeComponent } from './components/home/home.component';
import { AppointmentComponent } from './components/home/appointment/appointment.component';
import { LabComponent } from './components/home/lab/lab.component';
import { RadiologicalComponent } from './components/home/radiological/radiological.component';
import { MedicineComponent } from './components/home/medicine/medicine.component';
import { DiseasesComponent } from './components/home/diseases/diseases.component';
import { UserInfoComponent } from './components/home/user-info/user-info.component';
import { ManageAppointmentComponent } from './components/home/manage-appointment/manage-appointment.component';
import { CheckexaminationsComponent } from './components/home/checkexaminations/checkexaminations.component';
import { ManageLabComponent } from './components/home/manage-lab/manage-lab.component';
import { ViewAppointmentComponent } from './components/home/view-appointment/view-appointment.component';
import { ManageDoctorsComponent } from './components/home/manage-doctors/manage-doctors.component';
import { ManagePatientsComponent } from './components/home/manage-patients/manage-patients.component';
import { ManageAdminComponent } from './components/home/manage-admin/manage-admin.component';
import { ManagePersonalComponent } from './components/home/manage-personal/manage-personal.component';
import { ManageSecretaryComponent } from './components/home/manage-secretary/manage-secretary.component';
import { AccessDeniedComponent } from './components/home/access-denied/access-denied.component';
import { DataAnalysisComponent } from './components/home/data-analysis/data-analysis.component';




const routes: Routes = [
  { path: '', component: IndexComponent },
  { path: 'home', component: HomeComponent },
  { path: 'home/appointment', component: AppointmentComponent },
  { path: 'home/lab', component: LabComponent },
  { path: 'home/radiological', component: RadiologicalComponent },
  { path: 'home/medicine', component: MedicineComponent },
  { path: 'home/diseases', component: DiseasesComponent },
  { path: 'home/profile', component: UserInfoComponent },
  { path: 'home/manageappointment', component: ManageAppointmentComponent },
  { path: 'home/chechexaminations', component: CheckexaminationsComponent },
  { path: 'home/managelab', component: ManageLabComponent },
  { path: 'home/view-appointment', component: ViewAppointmentComponent },
  { path: 'home/manage-doctor', component: ManageDoctorsComponent },
  { path: 'home/manage-patient', component: ManagePatientsComponent },
  { path: 'home/manage-admin', component: ManageAdminComponent },
  { path: 'home/manage-personal', component: ManagePersonalComponent },
  { path: 'home/manage-secretary', component: ManageSecretaryComponent },
  { path: 'home/data-analysis', component:DataAnalysisComponent},
  
  { path: 'access-denied', component: AccessDeniedComponent },

  
  { path: '**', redirectTo: '/access-denied' }
];


@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
