import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Department, Doctor, RegisterData } from 'src/app/models/doctor';
import { loginRequestRegr } from 'src/app/models/patient';
import { Personal } from 'src/app/models/personal';
import { DoctorService } from 'src/app/services/doctor.service';
import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-manage-doctors',
  templateUrl: './manage-doctors.component.html',
  styleUrls: ['./manage-doctors.component.css']
})
export class ManageDoctorsComponent {
 doctor_list: Doctor[] = []; 
 departments: Department[] = [];
  isEditMode = false;
  selectedId :number | null = null;
  selectedDoctor: Doctor | null = null;
  admin: Personal | null= null;
  newDoctor: Doctor | null= null;
  control : boolean = false;
   constructor(private doctorservice:DoctorService,private personalservice:PersonalService,private router:Router)
   {
    
    this.admin = this.personalservice.personal

   }
   ngOnInit(): void {
      
    
    if (this.admin) {
      this.fetchDoctors()
    }
    else {
     this.router.navigate(['/']);
    }
    
}
fetchDoctors()
{
this.doctorservice.fetchDoctors().subscribe(
  (data:Doctor[]) =>
  {
    this.doctor_list = data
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
    this.selectedDoctor = this.doctor_list.find(doctor => doctor.doctor_id=== id) || null;


  }
  
  savePatient() {
    const updatedDoctor= this.doctor_list.find(doctor => doctor.doctor_id == this.selectedId);
    if (updatedDoctor && this.admin) {
      this.doctorservice.updateDoctor(updatedDoctor.doctor_id,this.admin.id,updatedDoctor).subscribe(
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
createNewDoctor()
{
this.control = true;
this.doctorservice.fetchDepartment().subscribe((data:Department[])=>
  {
    this.departments = data;
    
  },
  (error) => {
    console.error('Error fetching departments:', error);
  }
  );
  

}
addDoctor(firstName: string, lastName: string, gender: string, date: string, citizenshipNo: string, department: string, contactNumber: string, password: string) {
  // Kontroller
  if (firstName == "" || lastName == "" || gender == "" || contactNumber == "" || department == "" ||citizenshipNo === "" || password === "" || password.length < 8) {
    if (password.length < 8) {
      alert("Sifre en az 8 harf içermeli");
    }
    else
    {
      alert("Bir hata oluştu: Lütfen tüm alanları doldurun.");
    }
    
    return;
  }
  const doctor = new Doctor(1, firstName, lastName, date, gender, contactNumber, citizenshipNo,department,1);
  const doctor_reg = new loginRequestRegr(citizenshipNo, password);
  const registerData = new RegisterData(doctor, doctor_reg);
  if (this.admin) {
    this.doctorservice.addDoctor(registerData,this.admin.id).subscribe(
      (response: { message: string }) => { 
        if (response.message === "Success") {
          this.control =false;
          this.fetchDoctors();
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
deleteDoctor(id:number)
{
  if(this.admin)
  this.doctorservice.deleteDoctor(this.admin.id,id).subscribe(
      (response: { message: string }) => { 
        if (response.message === "Success") {
          this.control =false;
          this.fetchDoctors();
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
