import { Component } from '@angular/core';
import { Doctor } from 'src/app/models/doctor';
import { Patient } from 'src/app/models/patient';
import { Personal } from 'src/app/models/personal';
import { DoctorService } from 'src/app/services/doctor.service';
import { PatientService } from 'src/app/services/patient.service';
import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-access-denied',
  templateUrl: './access-denied.component.html',
  styleUrls: ['./access-denied.component.css']
})
export class AccessDeniedComponent {
  personal: Personal | null= null;
  doctor: Doctor | null= null;
  patient: Patient | null= null;
  control : boolean = false;
  constructor(private personalservice:PersonalService,private doctorservice:DoctorService,private patientservice:PatientService)
  {
    
  }
  ngOnInit(): void {
    this.personal = this.personalservice.personal;
    this.doctor = this.doctorservice.doctor_info;
    this.patient = this.patientservice.patient;

    // Kontrol yapısı, verilerin doğru şekilde alınıp alınmadığını kontrol eder
    if (this.personal || this.doctor || this.patient) {
      
      this.control = true;
      
    }
  }

 


}
