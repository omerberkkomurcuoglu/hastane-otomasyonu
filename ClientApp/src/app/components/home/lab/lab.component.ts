import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { LabResult, Patient } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';

@Component({
  selector: 'app-lab',
  templateUrl: './lab.component.html',
  styleUrls: ['./lab.component.css']
})
export class LabComponent implements OnInit {
  patient: Patient | null = null; // Hasta bilgisi
  testResult: LabResult[] = []; // Test sonuçları
  groupedData: Record<string, LabResult[]> = {}; // Gruplanmış test sonuçları
  groupedDataKeys: number[] = [];
  selectedDate:string = '';
  uniqueDates_list:string[]= [];
  constructor(private patientService: PatientService,private router:Router) {
    this.patient = this.patientService.patient;
  }

  ngOnInit(): void {
    
   
    if (this.patient) {
      this.showBloodTestResult();
    }
    else {
     this.router.navigate(['/']);
    }

  }

  showBloodTestResult() {
    if (this.patient) {
      this.patientService.getBloodTestResult(this.patient.id).subscribe(
        (data: LabResult[]) => {
          this.testResult = data;
          
          // Test sonuçlarını gruplama
          this.groupedData = this.testResult.reduce((acc, item) => {
            if (!acc[item.labtest_no]) {
              acc[item.labtest_no] = [];
            }
            acc[item.labtest_no].push(item);
            return acc;
          }, {} as Record<string, LabResult[]>);

          this.groupedDataKeys = Object.keys(this.groupedData).map(key => Number(key));

          this.groupedDataKeys.forEach(key => {
            if (this.groupedData[key] && this.groupedData[key].length > 0) {
              const requestDate = this.groupedData[key][0].request_date;
              if (this.uniqueDates_list.indexOf(requestDate) === -1) { // Eğer uniqueDates_list'te yoksa
                this.uniqueDates_list.push(requestDate);  // Bu tarihi ekle
              }
            }
          });
          
        }
      );
    }
  }
  




}
