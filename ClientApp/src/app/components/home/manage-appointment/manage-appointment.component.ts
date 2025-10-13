import { Component } from '@angular/core';
import { Appointments, ExaminationStatus, Personal } from 'src/app/models/personal';
import { PersonalService, } from 'src/app/services/personal.service';
import { SwitchService } from 'src/app/services/switch.service';
import { NgbDatepickerModule, NgbDateStruct  } from '@ng-bootstrap/ng-bootstrap';
import { DoctorSummary } from 'src/app/models/doctor';

import { Router } from '@angular/router';
@Component({
  selector: 'app-manage-appointment',
  templateUrl: './manage-appointment.component.html',
  styleUrls: ['./manage-appointment.component.css']
})
export class ManageAppointmentComponent {
  control:number;
  secretary : Personal | null=null;
  model: NgbDateStruct | undefined;
  appointments : Appointments[] = [];
  doctorsummary : DoctorSummary[] = [];
  examinationstatuslist : ExaminationStatus[]= [];
  select : number | null = null;
  selectDoctor :string  | undefined;
  selectDoctorLast :string  | undefined;
  constructor(private switchservice:SwitchService,private personalservice:PersonalService,private router:Router)
  {
    this.control = switchservice.getControl()
    this.secretary = this.personalservice.personal;
    
  }
  ngOnInit(): void {
      
      // hali hazırda mevcut muayene var mı onun kontrolü router değişince gitmesin diye 
      
      if (this.secretary) {
       
      }
      else {
       this.router.navigate(['/']);
      }
      
  }
  // doctoru seçme
  selectDoctorByID(select: number)
  {
    this.select =select;
    const doctor =this.doctorsummary.find(doc=>doc.doctor_id == select)
    this.selectDoctor = doctor?.doctor_name
    this.selectDoctorLast = doctor?.doctor_lastname
  }
  // gün seçme 
  onDateSelect() {
    console.log('Selected date: ', this.model);
  }
  formatDate(model: { year: number, month: number, day: number }): string {
    return `${model.year}-${model.month < 10 ? '0' + model.month : model.month}-${model.day < 10 ? '0' + model.day : model.day}`;
  }
  // secretaryid sine göre randevuları getirme ve sekreterın department ismine göre doctorları getirme 
  // belki düzeltme 
  getAppointmentsBySecretaryId()
  {
    
    if(this.model && this.secretary?.id)
    {
      let formattedDate: string = this.formatDate(this.model)
      this.personalservice.getAppointmentsBySecretaryId(this.secretary.id,formattedDate).subscribe(
        (data:Appointments[]) =>{
          this.appointments = data
          
        }
      );
      this.personalservice.getDoctorsByDepartmentName(this.secretary.department_name).subscribe(
        (data:DoctorSummary[]) =>{
          this.doctorsummary = data;
          this.startExamination(0)
       
        },
        (error) => {
          console.error("Hata Detayı:", error);
          }
      );
      

    }
    else{
      alert("Eksik veri")
    }
  }
 
  // muayene başlatma 
  startExamination(appointment_no:number)
  {
   
    if (this.secretary)
    {      
      this.personalservice.startExamination(appointment_no,this.secretary.id).subscribe(
        (response:ExaminationStatus[]) => {   
          this.examinationstatuslist = response
          this.appointments = this.appointments.filter(appointment =>
            !this.examinationstatuslist.some(status => status.appointment_no === appointment.appointment_no)
          );
                 
        },
        (error) => {
          console.error("Hata Detayı:", error);
        }
      );
    }
   
  }
  // muayene bitirme status 1 den  0 yapma 
  endExamination(exam_id:number,index:number)
  {
    this.personalservice.endExamination(exam_id).subscribe(
      (response: { message: string }) => { 
        if (response.message === "Success") {
          this.startExamination(0)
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
