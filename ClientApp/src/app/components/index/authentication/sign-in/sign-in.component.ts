import { Component } from '@angular/core';
import { Patient } from 'src/app/models/patient';
import { PatientService } from 'src/app/services/patient.service';
import { Router } from '@angular/router';
import { SwitchService } from 'src/app/services/switch.service';
import { DoctorService } from 'src/app/services/doctor.service';
import { Doctor } from 'src/app/models/doctor';
import { PersonalService } from 'src/app/services/personal.service';
import { Personal } from 'src/app/models/personal';
@Component({
  selector: 'app-sign-in',
  templateUrl: './sign-in.component.html',
  styleUrls: ['./sign-in.component.css']
})
export class SignInComponent {
  citizenshipNo: string = '';
  password: string = '';
  errorMessage:string = "";
  control : number;
  switchInOrUp : boolean ;
  constructor(private patientservice:PatientService,private router: Router,public switchservice:SwitchService,private doctorservice : DoctorService,
    private personalservice:PersonalService)
  
  {
    this.control = this.switchservice.getControl();
    this.switchInOrUp = this.switchservice.getSwitchInOrUp();
  }  

  verify(citizenshipNo: string, password: string) {
    if (citizenshipNo == "" || password =="")
      {
        alert("Bir hata oluştu: Lütfen tüm alanlari doldurun.");
        return 
      }
    if (this.control==1)
    {
    //  patient.service olan post olarak yollayan methoda asenkron yapıp dönen mesajı aldık
    this.patientservice.verifyPassword(citizenshipNo, password).subscribe( 
        (patient: Patient) => {
          this.patientservice.setPatient(patient);  // Başarılıysa hasta bilgilerini sakla
            
          this.router.navigate(['/home']);
            
        },
        (error) => {
          alert("Bir hata oluştu: Bilgileri dogru giriniz.");
        }
      );
    }
    if (this.control==2)
    {
      this.doctorservice.verifyPassword(citizenshipNo,password).subscribe(
        (doctor:Doctor) =>
        {
          this.doctorservice.setDoctor(doctor);
          this.router.navigate(['/home']);
        }
      );
    }
    if (this.control==3)
      {
        this.personalservice.verifyPassword(citizenshipNo,password).subscribe(
          (personal:Personal) =>
          {
            this.personalservice.setPersonal(personal);
            this.router.navigate(['/home']);
          }
        );
      }




  }
  toggleSwitchInOrUp() {
    this.switchservice.toggleSwitchInOrUp();
    this.switchInOrUp =this.switchservice.getSwitchInOrUp();
  }
 
  

}
