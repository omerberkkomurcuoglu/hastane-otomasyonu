import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { loginRequestRegr } from 'src/app/models/patient';
import { Personal,RegisterData } from 'src/app/models/personal';

import { PersonalService } from 'src/app/services/personal.service';

@Component({
  selector: 'app-manage-admin',
  templateUrl: './manage-admin.component.html',
  styleUrls: ['./manage-admin.component.css']
})
export class ManageAdminComponent {
admin_list : Personal[] = []
isEditMode = false;
selectedId :number | null = null;
personal: Personal | null= null;
selectedAdmin: Personal | null = null; // Seçilen hastayı tutacak değişken
personalT = 'Admin';
control :boolean = false;
constructor(private personalservice:PersonalService,private router:Router)
   {

    
    this.personal = this.personalservice.personal
    
    

   }
   ngOnInit(): void {
    if (this.personal?.department_name == 'Super-Admin') {
      this.fetchAdmin()
    }
    else {
     this.router.navigate(['/access-denied']);
    }
  }
   fetchAdmin()
   {
    
    this.personalservice.fetchPersonal(this.personalT).subscribe(
      (data:Personal[]) =>
      {
        this.admin_list = data
        
      },
      (error) => {
        console.error("API Error:", error);
      }
    )
   }
toggleEditMode(id: number) {
  this.isEditMode = true;
  this.selectedId = id;
  this.selectedAdmin = this.admin_list.find(admin => admin.id === id) || null;
}

savePatient() {  
  const updatedPatient = this.admin_list.find(admin => admin.id == this.selectedId);
    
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
addAdmin(firstName: string, lastName: string, gender: string, date: string, citizenshipNo: string, department: string, contactNumber: string, password: string) {
  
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
          this.fetchAdmin();
         
  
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
