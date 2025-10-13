import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Diseases, Patient } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';

@Component({
  selector: 'app-diseases',
  templateUrl: './diseases.component.html',
  styleUrls: ['./diseases.component.css']
})
export class DiseasesComponent {
  diseases_list : Diseases[] = [];
  patient : Patient | null = null;
  constructor(private patientservice:PatientService,private router:Router)
  {
    this.patient = this.patientservice.patient;
  }
  ngOnInit(): void {
    if (this.patient) {
      this.getDiseasesById();
    }
    else {
     this.router.navigate(['/']);
    }

  }

  getDiseasesById()
  {
    if (this.patient) 
    {
      this.patientservice.getDiseasesById(this.patient.id).subscribe(
        (data:Diseases[])=>
        {
          this.diseases_list = data;
          
        },
      (error) => {
        console.error("Hata Detayı:", error);
      }
      );
    }
  }
}
