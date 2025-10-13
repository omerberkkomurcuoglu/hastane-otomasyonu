import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { MedicineInfo } from 'src/app/models/medicines';
import { Patient } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';

@Component({
  selector: 'app-medicine',
  templateUrl: './medicine.component.html',
  styleUrls: ['./medicine.component.css']
})
export class MedicineComponent {
  patient: Patient | null = null;
  Medicines: MedicineInfo[] = [];
  constructor(private patientservice: PatientService,private router:Router)
  {
    this.patient = this.patientservice.patient;
  }
  ngOnInit(): void {
    
    
    if (this.patient) {
      this.showMedicines()
    }
    else {
     this.router.navigate(['/']);
    }
    
  }
  showMedicines(){
    if(this.patient?.citizenshipNo)
      {
        this.patientservice.getMedicines(Number(this.patient?.citizenshipNo)).subscribe(
          (data:MedicineInfo[])=>{
           this.Medicines = data
           console.log(this.Medicines)
          }
          ,
          (error) => {
            console.error("Hata Detayı:", error);
          }
        );
    
      }
}



}
