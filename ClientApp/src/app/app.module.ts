import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import {HttpClientModule} from '@angular/common/http';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { IndexComponent } from './components/index/index.component';
import { HomeComponent } from './components/home/home.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { AuthenticationComponent } from './components/index/authentication/authentication.component';
import { SignInComponent } from './components/index/authentication/sign-in/sign-in.component';
import { SignUpComponent } from './components/index/authentication/sign-up/sign-up.component';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { FormsModule } from '@angular/forms';
import { BannerCoverComponent } from './components/index/banner-cover/banner-cover.component';
import { NavbarComponent } from './components/layout/navbar/navbar.component';
import { SidebarComponent } from './components/layout/sidebar/sidebar.component';
import { AppointmentComponent } from './components/home/appointment/appointment.component';
import { LabComponent } from './components/home/lab/lab.component';
import { RadiologicalComponent } from './components/home/radiological/radiological.component';
import { DiseasesComponent } from './components/home/diseases/diseases.component';
import { MedicineComponent } from './components/home/medicine/medicine.component';
import { UserInfoComponent } from './components/home/user-info/user-info.component';
import { FooterComponent } from './components/layout/footer/footer.component';
import { ManageAppointmentComponent } from './components/home/manage-appointment/manage-appointment.component';
import { CheckexaminationsComponent } from './components/home/checkexaminations/checkexaminations.component';
import { ManageLabComponent } from './components/home/manage-lab/manage-lab.component';
import { ViewAppointmentComponent } from './components/home/view-appointment/view-appointment.component';
import { ManageDoctorsComponent } from './components/home/manage-doctors/manage-doctors.component';
import { ManagePatientsComponent } from './components/home/manage-patients/manage-patients.component';
import { ManagePersonalComponent } from './components/home/manage-personal/manage-personal.component';
import { ManageAdminComponent } from './components/home/manage-admin/manage-admin.component';
import { ManageSecretaryComponent } from './components/home/manage-secretary/manage-secretary.component';
import { AccessDeniedComponent } from './components/home/access-denied/access-denied.component';
import { DataAnalysisComponent } from './components/home/data-analysis/data-analysis.component';



@NgModule({
  declarations: [
    AppComponent,
    IndexComponent,   
    HomeComponent,
   
    AuthenticationComponent,
    SignInComponent,
    SignUpComponent,
    BannerCoverComponent,
    NavbarComponent,
    SidebarComponent,
    AppointmentComponent,
    LabComponent,
    RadiologicalComponent,
    DiseasesComponent,
    MedicineComponent,
    UserInfoComponent,
    FooterComponent,
    ManageAppointmentComponent,
    CheckexaminationsComponent,
    ManageLabComponent,
    ViewAppointmentComponent,
    ManageDoctorsComponent,
    ManagePatientsComponent,
    ManagePersonalComponent,
    ManageAdminComponent,
    ManageSecretaryComponent,
    AccessDeniedComponent,
    DataAnalysisComponent,

   
    
   
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    HttpClientModule,
    BrowserAnimationsModule,
    NgbModule,
    FormsModule,

  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
