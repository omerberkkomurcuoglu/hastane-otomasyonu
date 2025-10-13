import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Department } from 'src/app/models/doctor';
import { loginRequestRegr } from 'src/app/models/patient';
import { Personal, RegisterData } from 'src/app/models/personal';
import { DoctorService } from 'src/app/services/doctor.service';
import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-manage-secretary',
  templateUrl: './manage-secretary.component.html',
  styleUrls: ['./manage-secretary.component.css']
})
export class ManageSecretaryComponent {
personel_list : Personal[] = [];
departments: Department[] = [];
isEditMode = false;
selectedId :number | null = null;
personal: Personal | null= null;
selectedAdmin: Personal | null = null;
personalT = 'Secretary';
control :boolean = false;
constructor(private personalservice:PersonalService,private router:Router,private doctorservice:DoctorService)
   {
    
    this.personal = this.personalservice.personal

   }
ngOnInit(): void {
if (this.personal) {
  this.fetchSecretary()
}
else {
  this.router.navigate(['/']);
}
    
  }
   fetchSecretary()
   {
    
    this.personalservice.fetchPersonal(this.personalT).subscribe(
      (data:Personal[]) =>
      {
        this.personel_list = data
        
      },
      (error) => {
        console.error("API Error:", error);
      }
    )
   }
toggleEditMode(id: number) {
  this.isEditMode = true;
  this.selectedId = id;
  this.selectedAdmin = this.personel_list.find(personal  => personal.id === id) || null;
}

savePatient() {  
  const updatedPatient = this.personel_list.find(personal => personal.id == this.selectedId);
    
  if (updatedPatient && this.personal) {
    this.personalservice.updatePersonal(updatedPatient.id,this.personal.id, updatedPatient).subscribe(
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
createNewSecretary()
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
addSecretary(firstName: string, lastName: string, gender: string, date: string, citizenshipNo: string, department: string, contactNumber: string, password: string) {
  
  if (firstName == "" || lastName == "" || gender == "" || contactNumber == "" || department == "" ||citizenshipNo === "" || password === "" || password.length < 8) {
    alert("Bir hata oluştu: Lütfen tüm alanları doldurun.");
    return;
  }
  const personal = new Personal(1,department,firstName, lastName, date, gender, contactNumber, citizenshipNo,department,1);
  const personal_reg = new loginRequestRegr(citizenshipNo, password);
  const registerData = new RegisterData(personal, personal_reg,this.personalT);
  if (this.personal) {
    this.personalservice.addPersonal(registerData,this.personal.id).subscribe(
      (response: { message: string }) => { 
        if (response.message === "Success") {
          this.control =false;        
          this.fetchSecretary();
         
  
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













}
