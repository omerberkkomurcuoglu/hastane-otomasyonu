import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AppointmentsP, Patient } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';

@Component({
  selector: 'app-view-appointment',
  templateUrl: './view-appointment.component.html',
  styleUrls: ['./view-appointment.component.css']
})
export class ViewAppointmentComponent {
patient: Patient | null = null;
appointment_list : AppointmentsP[] = [];

constructor(private patientservice:PatientService,private router:Router)
  { 
    this.patient = this.patientservice.patient
     
  }
  ngOnInit(): void 
  {
    
    
    if (this.patient) {
      this.getAppointmentsById()
    }
    else {
     this.router.navigate(['/']);
    }
    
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
deleteAppointmentById(select:number )
{
  
  this.patientservice.deleteAppointmentById(select).subscribe(
    (response: { message: string }) => {
      if (response.message === "Success") {
        this.appointment_list = this.appointment_list.filter(
          appointment => appointment.appointment_no !== select
        );
      } else {
        alert("Bir hata oluştu");
      }
    },
    (error) => {
      
      console.error("Hata Detayı:", error);
    });
  
}






}
