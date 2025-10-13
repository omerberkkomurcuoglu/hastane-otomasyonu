import { Component } from '@angular/core';
import { BloodTestNameList, Doctor, ExamInfo } from 'src/app/models/doctor';
import { medicineList,MedicineInfo } from 'src/app/models/medicines';
import { DoctorService } from 'src/app/services/doctor.service';
import {  } from 'src/app/models/medicines';
import { PatientService } from 'src/app/services/patient.service';
import { Diseases, LabResult } from 'src/app/models/patient';
import { Router } from '@angular/router';

@Component({
  selector: 'app-checkexaminations',
  templateUrl: './checkexaminations.component.html',
  styleUrls: ['./checkexaminations.component.css']
})
export class CheckexaminationsComponent {
  doctor: Doctor | null = null;
  examInfo: ExamInfo | null = null;
  select : number =-1; 
  selectedMedicine: string = ''; // Seçilen ilaç
  selectedDosage : string  = "";
  selectedDuration : string ="";
  patient_medicineList: MedicineInfo[] = [];
  Medicines: MedicineInfo[] = [];
  isModalVisible :boolean = false;
  medicineList = medicineList; // Orijinal ilaç listesi  
  bloodtestname_list : BloodTestNameList[] = [];
  test : string = '';
  selectedTests: any[] = [];
  testResult: LabResult[] = []; // Test sonuçları
  groupedData: Record<string, LabResult[]> = {}; // Gruplanmış test sonuçları
  groupedDataKeys: number[] = [];
  selectedDate:string = '';
  selectedBodyArea: string[]= [];
  reportData_illness:string = '';
  reportData_details:string = '';
  diseases_list : Diseases[] = [];

 constructor(private doctorservice:DoctorService,private patientservice:PatientService,private router:Router)
 {
  this.doctor = this.doctorservice.doctor_info; 
 }
 
 ngOnInit(): void 
 {   
  if (!this.doctor) {
    this.router.navigate(['/']);
  }
  
 }
// doktor id sine göre mevcut durumdaki muayeneleri getir
 getExamByDoctorId()
 {
  this.patient_medicineList = [];
  this.select = 0
  if(this.doctor?.doctor_id){
  this.doctorservice.getExamByDoctorId(this.doctor?.doctor_id).subscribe(
    (data:ExamInfo) =>
    {
      this.examInfo = data
      
    },
    (error) => {
      
      console.error('Exam bilgileri alınırken hata oluştu:', error);
    }
    );
   }
 }
 setActionList(select:number)
 {
  
  this.select =select;
  if(select==1)
    {
      this.getDiseasesById()
    }
  if(select==2)
  {
    this.showMedicines()
  }
  if(select==4)
  {
    this.getBloodTestName()
  }
  if(select==5)
  {
    this.showBloodTestResult()
  }

 }
 // ilaç listesine ilaç ekliyoruz 
 addMedicine(dosage: string, duration: string) {
  if (this.selectedMedicine && this.examInfo?.log_id) {
    const newMedicine: MedicineInfo = {
      log_id: this.examInfo?.log_id,
      name: this.selectedMedicine,
      dosage: dosage,
      duration: duration
    };

    // Eğer aynı ilaç listede yoksa ekle
    const alreadyExists = this.patient_medicineList.some(
      medicine => medicine.name === newMedicine.name
    );
    this.selectedMedicine = ''; // İlaç adını sıfırla
      this.selectedDosage = "";
      this.selectedDuration = "";

    if (!alreadyExists) {
      this.patient_medicineList.push(newMedicine);
      
    } else {
      
      alert('Bu ilaç zaten listeye eklenmiş.');
    }
  }
}


removeMedicine(medicine: MedicineInfo) {
  const index = this.patient_medicineList.indexOf(medicine);
  if (index !== -1) {
    this.patient_medicineList.splice(index, 1); // İlaç listeden çıkarılır
  }
}
showModal()
{
  this.isModalVisible = true;
}
hideModal()
{
  this.isModalVisible= false;
}
// listedeki ilaçları reçete yaz ve dönüşte listeyi boşalt 
writePrescription() {
  this.isModalVisible = false;
 
  if (this.patient_medicineList && this.patient_medicineList.length > 0) {
    this.doctorservice.writePrescription(this.patient_medicineList).subscribe(
      (response: { message: string }) => {
        if (response.message === "Success") {
          this.patient_medicineList = [];
        } else {
          alert("Bir hata oluştu");
        }
      },
      (error) => {
        console.error("Hata Detayı:", error);
      }
    );
    } 
  }
// kişiye ait kullanılan ilaçları göster 
showMedicines()
{
  if(this.examInfo?.citizenshipno)
  {
    this.patientservice.getMedicines(Number(this.examInfo.citizenshipno)).subscribe(
      (data:MedicineInfo[])=>{
       this.Medicines = data
      
      }
      ,
      (error) => {
        console.error("Hata Detayı:", error);
      });
  }  
}
getBloodTestName()
{
  this.doctorservice.getBloodTestName().subscribe(
    (data:BloodTestNameList[])=>
      {
        this.bloodtestname_list =data
      },
      (error) => {
        console.error("Hata Detayı:", error);
      });
}
// chatgpt bakıldı
onCheckboxChange(event: Event, testName: string): void {
  const checkbox = event.target as HTMLInputElement;
  if (checkbox.checked) {
    // Eğer checkbox seçiliyse, listeye ekle
    this.selectedTests.push(testName);
  } else {
    // Eğer checkbox seçili değilse, listeden çıkar
    this.selectedTests = this.selectedTests.filter(test => test !== testName);
  }
}

requestBloodTest()
{ 
  this.examInfo?.log_id
  this.selectedTests.forEach((element, index) => {
    if (index === 0) {
      this.test = element;
    } else {
      this.test += ',' + element;
    }
  });
  if(this.test && this.examInfo?.log_id)
  {
   
  this.doctorservice.requestBloodTest(this.test,this.examInfo?.log_id).subscribe(
    (response: { message: string }) => {
      if (response.message === "Success") {
        this.selectedTests = []
      } else {
        alert("Bir hata oluştu");
      }
    },
    (error) => {
      
      console.error("Hata Detayı:", error);
    });
  }
}

showBloodTestResult() {
    if (this.examInfo) {
      this.patientservice.getBloodTestResult(this.examInfo.patient_no).subscribe(
        (data: LabResult[]) => {
          this.testResult = data;
          console.log(this.testResult)

          // Test sonuçlarını gruplama
          this.groupedData = this.testResult.reduce((acc, item) => {
            if (!acc[item.labtest_no]) {
              acc[item.labtest_no] = [];
            }
            acc[item.labtest_no].push(item);
            return acc;
          }, {} as Record<string, LabResult[]>);

          this.groupedDataKeys = Object.keys(this.groupedData).map(key => Number(key));
        }
      );
    }
  }

onBodyPartClick(part: string) {
  const index = this.selectedBodyArea.indexOf(part);
  if (index == -1) {
    this.selectedBodyArea.push(part);
  }
  
  
}
removeBodyPart(part: string)
{
  const index = this.selectedBodyArea.indexOf(part);
  if (index !== -1) {
    this.selectedBodyArea.splice(index, 1); // İlaç listeden çıkarılır
  }
}
writeReport()
{
  if(this.reportData_illness && this.examInfo && this.doctor)
  {
    this.doctorservice.writeReport(this.examInfo?.log_id,this.doctor?.doctor_id,this.reportData_illness,this.reportData_details).subscribe(
      (response: { message: string }) => {
        if (response.message === "Success") {
          alert("Success ");
          this.reportData_details = ''
          this.reportData_illness = ''
        } else {
          alert("Bir hata oluştu");
        }
      },
      (error) => {
        
        console.error("Hata Detayı:", error);
      });
    

  }
}
clearReport()
{
  this.reportData_details = ''
  this.reportData_illness = ''
}
getDiseasesById()
  {
    if (this.examInfo) 
    {
      this.patientservice.getDiseasesById(this.examInfo.patient_no).subscribe(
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

