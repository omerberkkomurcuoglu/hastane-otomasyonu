import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { BloodTest, Personal } from 'src/app/models/personal';
import { PersonalService } from 'src/app/services/personal.service';
import { SwitchService } from 'src/app/services/switch.service';

@Component({
  selector: 'app-manage-lab',
  templateUrl: './manage-lab.component.html',
  styleUrls: ['./manage-lab.component.css']
})
export class ManageLabComponent {
  control:number;
  labPersonal : Personal | null=null;
  bloodtest_list : BloodTest[] = [];
  isModalVisible :boolean = false;
  activeTest : BloodTest | null=null;
  testlist: string[] = [];
  values: number[] = [];
    
  constructor(private switchservice:SwitchService,private personalservice:PersonalService,private router:Router)
  {
    this.control = switchservice.getControl()
    this.labPersonal = this.personalservice.personal;
    
  }
  ngOnInit(): void {
    
    
    if (this.labPersonal) {
      this.getBloodTest()
    }
    else {
     this.router.navigate(['/']);
    }
    
  }
  getBloodTest()
  {
    this.personalservice.getBloodTest().subscribe(
      (data:BloodTest[])=>
      {
        this.bloodtest_list = data
        console.log(this.bloodtest_list)
        
      }
    )
  }
  showModal(test:BloodTest)
{
  this.activeTest = test
  this.isModalVisible = true;
  if (this.activeTest)
  {
    this.testlist = this.activeTest.test_details.split(",");

  }

}
hideModal()
{
  this.isModalVisible= false;
  this.activeTest = null;
  this.testlist = [];
  this.values = [];
}
submit()
{
  if(this.activeTest && this.values)
  {
   
  this.personalservice.saveBloodTest(this.activeTest?.test_id,this.values.join(',')).subscribe(
    (response: { message: string }) => { 
      if (response.message == "Success") {
        
        this.bloodtest_list = this.bloodtest_list.filter(item => item !== this.activeTest)
        
        this.hideModal();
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
