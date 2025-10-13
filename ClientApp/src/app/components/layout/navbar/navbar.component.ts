import { Component } from '@angular/core';
import { PatientService } from 'src/app/services/patient.service';
import { Patient } from 'src/app/models/patient';
import { Router } from '@angular/router';
@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.css']
})
export class NavbarComponent {
    patient: Patient | null = null;
    constructor(private patientservice:PatientService,private router:Router)
    {

    }
    ngOnInit(): void {
      this.patient = this.patientservice.patient;
    }
    logout(): void {
      this.patientservice.logout(); // Çıkış işlemi
      this.patient = null;
      this.router.navigate(['/']);
    }
    
}
