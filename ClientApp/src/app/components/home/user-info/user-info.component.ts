import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Doctor } from 'src/app/models/doctor';
import { Patient } from 'src/app/models/patient';
import { Personal } from 'src/app/models/personal';
import { DoctorService } from 'src/app/services/doctor.service';
import { PatientService } from 'src/app/services/patient.service';
import { PersonalService } from 'src/app/services/personal.service';
import { SwitchService } from 'src/app/services/switch.service';

@Component({
  selector: 'app-user-info',
  templateUrl: './user-info.component.html',
  styleUrls: ['./user-info.component.css']
})
export class UserInfoComponent {
    patient: Patient | null = null;
    doctor: Doctor | null = null;
    personal: Personal | null = null;
    control :number;
    constructor(private patientservice:PatientService,private personalservice:PersonalService,private doctorservice:DoctorService,private router:Router,
      private switchservice: SwitchService)
    {
      this.control = switchservice.getControl();
    }
    ngOnInit(): void {
      if (this.control == 1) {
        this.patient = this.patientservice.patient;
        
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
    

}
