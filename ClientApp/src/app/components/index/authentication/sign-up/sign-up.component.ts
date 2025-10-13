import { Component } from '@angular/core';
import { NgbDatepickerModule, NgbDateStruct  } from '@ng-bootstrap/ng-bootstrap';
import { Patient, loginRequestRegr, RegisterData } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';
import { SwitchService } from 'src/app/services/switch.service';

@Component({
  selector: 'app-sign-up',
  templateUrl: './sign-up.component.html',
  styleUrls: ['./sign-up.component.css'],
})
export class SignUpComponent {
  switchInOrUp: boolean;
  model: NgbDateStruct | undefined; // Tarih modelini belirtin

  constructor(public switchservice: SwitchService, private patientservice: PatientService) {
    this.switchInOrUp = this.switchservice.getSwitchInOrUp();
  }

  onDateSelect(date: NgbDateStruct) {
    this.model = date; 
    
  }

  toggleSwitchInOrUp() {
    this.switchservice.toggleSwitchInOrUp();
    this.switchInOrUp = this.switchservice.getSwitchInOrUp();
  }

  addPatient(firstName: string, lastName: string, dateofbirth: NgbDateStruct | undefined, gender: string, contactNumber: string, citizenshipNo: string, password: string) {
    // Kontroller
    if (firstName == "" || lastName == "" || gender == "" || contactNumber == "" || citizenshipNo === "" || password === "" || password.length < 8) {
      alert("Bir hata oluştu: Lütfen tüm alanları doldurun.");
      return;
    }
    // DateTime'a dönüştürme
    const formattedDate = dateofbirth ? `${dateofbirth.year}-${dateofbirth.month < 10 ? '0' + dateofbirth.month : dateofbirth.month}-${dateofbirth.day < 10 ? '0' + dateofbirth.day : dateofbirth.day}` : '';
    const patient = new Patient(1, firstName, lastName, formattedDate, gender, contactNumber, citizenshipNo,1);
    const patient_pass = new loginRequestRegr(citizenshipNo, password);
    const registerData = new RegisterData(patient, patient_pass);
    console.log(formattedDate);
    
    this.patientservice.addPatient(registerData).subscribe(
      (response: { message: string }) => { // Yanıtı nesne olarak bekliyoruz
        if (response.message === "Success") {
          this.toggleSwitchInOrUp();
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
