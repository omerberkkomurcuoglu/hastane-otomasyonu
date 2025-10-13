import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Patient } from 'src/app/models/patient';
import { Personal } from 'src/app/models/personal';
import { PatientService } from 'src/app/services/patient.service';
import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-manage-patients',
  templateUrl: './manage-patients.component.html',
  styleUrls: ['./manage-patients.component.css']
})
export class ManagePatientsComponent {
   patient_list: Patient[] = []; 
   isEditMode = false;
   selectedId :number | null = null;
   personal: Personal | null= null;
   selectedPatient: Patient | null = null; // Seçilen hastayı tutacak değişken
   constructor(private patientservice:PatientService,private personalservice:PersonalService,private router:Router)
   {
   
    this.personal = this.personalservice.personal
   }
   ngOnInit(): void {
    
    
    if (this.personal) {
      this.fetchPatients()
    }
    else {
     this.router.navigate(['/']);
    }
    
  }
   fetchPatients()
   {
    this.patientservice.fetchPatients().subscribe(
      (data:Patient[]) =>
      {
        this.patient_list = data
      },
      (error) => {
        console.error("API Error:", error);
      }
    )
   }
   toggleEditMode(id: number) {
    this.isEditMode = true;
    this.selectedId = id;

    // Düzenleme moduna girdiğinde hastayı buluyoruz
    this.selectedPatient = this.patient_list.find(patient => patient.id === id) || null;


  }
  
  savePatient() {  
    const updatedPatient = this.patient_list.find(patient => patient.id == this.selectedId);
    
    if (updatedPatient && this.personal) {
      this.patientservice.updatePatient(updatedPatient.id,this.personal.id, updatedPatient).subscribe(
        (response : { message: string }) => {
          
          this.isEditMode = false;
          this.selectedId = null;
        },
        (error) => {
          console.error('Güncelleme hatası:', error);
        }
      );
    }    
   
  }
  cancelEdit() {
    
    this.isEditMode = false;
    this.selectedId = null;
    
  }
  

}
