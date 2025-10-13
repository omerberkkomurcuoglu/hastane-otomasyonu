import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Doctor } from 'src/app/models/doctor';
import { AppointmentsP, Patient } from 'src/app/models/patient';
import { Personal } from 'src/app/models/personal';
import { DoctorService } from 'src/app/services/doctor.service';
import { PatientService } from 'src/app/services/patient.service';
import { PersonalService } from 'src/app/services/personal.service';
import { SwitchService } from 'src/app/services/switch.service';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent {
  patient: Patient | null = null;
  doctor: Doctor | null = null;
  personal: Personal | null= null;
  control :number
  appointment_list : AppointmentsP[] = [];
  months: string[] = [
    "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
    "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
  ];
  constructor(private patientservice:PatientService,private switchservice: SwitchService,private doctorservice:DoctorService,
    private personalservice:PersonalService,private router:Router)
  { 
    this.control = switchservice.getControl();
    
     
  }
  ngOnInit(): void {
    if (this.control == 1) {
      this.patient = this.patientservice.patient;
      this.getAppointmentsById()
    } else if (this.control == 2) {
      this.doctor = this.doctorservice.doctor_info;
    }
    else if (this.control == 3) {
      this.personal = this.personalservice.personal;
    }
    else{
      this.router.navigate(['/']);
    }
  }
  getMonth(monthNumber: string): string {   
    const monthIndex = parseInt(monthNumber, 10) - 1;
    console.log(this.months[monthIndex])
    return this.months[monthIndex]; 
  }
  logout(): void {
    if (this.control==1)
    {
      this.patientservice.logout(); 
    }
    if (this.control==2)
    {
      this.doctorservice.logout();
    }
    if (this.control==2)
      {
        this.personalservice.logout();
      }
    this.patient = null;
    this.doctor = null;
    this.personal = null;
    
  }
  getAppointmentsById()
  {
    if(this.patient)
    {    
      
      this.patientservice.getAppointmentsById(this.patient.id).subscribe(
        (data: AppointmentsP[]) => {
          
        
          this.appointment_list = data;
         
        },
        (error) => {
          console.error("API Error:", error);
        }
      );
      


    }
  }
  

}
