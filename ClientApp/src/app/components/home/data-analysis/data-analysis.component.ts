import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AppointmentInfo, DoctorInfo, HospitalManagementData, PatientInfo, Personal, StaffInfo } from 'src/app/models/personal';
import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-data-analysis',
  templateUrl: './data-analysis.component.html',
  styleUrls: ['./data-analysis.component.css']
})
export class DataAnalysisComponent {
  personal: Personal | null = null;
  data : HospitalManagementData | null = null;
  selectedOption: string = 'doctors';
constructor(private personalservice:PersonalService,private router:Router)
   {
    this.personal = this.personalservice.personal
   }
   ngOnInit(): void {
    if (this.personal?.department_name == 'Hospital-Manager') {
      this.getData()
    }
    else {
     this.router.navigate(['/access-denied']);
    }
  }
  getData()
  {
   this.personalservice.getData().subscribe(
   (data:HospitalManagementData) =>
   {
      this.data = data
      console.log(this.data)
   },
   (error) => {
     console.error("API Error:", error);
   }
   );
  }
  selectOption(option: string) {
    this.selectedOption = option;
  }



}
