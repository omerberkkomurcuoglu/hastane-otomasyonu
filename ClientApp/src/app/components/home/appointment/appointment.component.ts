import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { NgbDatepickerModule, NgbDateStruct  } from '@ng-bootstrap/ng-bootstrap';
import { Department ,Doctor, DoctorSummary,AppointmentStatus} from 'src/app/models/doctor';
import { Patient } from 'src/app/models/patient';
import { DoctorService } from 'src/app/services/doctor.service';
import { PatientService } from 'src/app/services/patient.service';
@Component({
  selector: 'app-appointment',
  templateUrl: './appointment.component.html',
  styleUrls: ['./appointment.component.css']
})
export class AppointmentComponent {
  selectedDepartment: string = ''; // Seçilen değeri tutacak değişken
  selectedDoctor: string = '';
  model: NgbDateStruct | undefined; // Tarih modelini belirtin
  selectedTime : string = '';
  departments: Department[] = [];
  doctors : DoctorSummary[] = [];
  appointmentHours : AppointmentStatus[] = [];
  selectedDoctorData: DoctorSummary | undefined;
  patient: Patient | null = null;
 constructor(private doctorservice:DoctorService,private patientservice:PatientService,private router:Router )
 {
  this.patient = this.patientservice.patient;

 }
  ngOnInit(): void {
    if (this.patient) {
      this.fetchDepartments();
    }
    else {
     this.router.navigate(['/']);
    }
          
  }
  onDateSelect() {
    console.log('Selected date: ', this.model);
  }
  // Bütün bölümleri getiriyor
  fetchDepartments(): void
  {
    this.doctorservice.fetchDepartment().subscribe((data:Department[])=>
    {
      this.departments = data;
      
    },
    (error) => {
      console.error('Error fetching departments:', error);
    }
    );
  }
  // department id sine göre o bölümdeki doktorları getiriyor 
  fetchDoctorById(select:string)
  {
    this.selectedDoctor = ""
    const selectNumber = Number(select);
    console.log(select)
    this.doctorservice.fetchDoctorById(selectNumber).subscribe((data:DoctorSummary[])=>
    {
      this.doctors = data;
      
    },
    (error) => {
      console.error('Error fetching doctors:', error);
    }
    );
  }
  
  formatDate(model: { year: number, month: number, day: number }): string {
  return `${model.year}-${model.month < 10 ? '0' + model.month : model.month}-${model.day < 10 ? '0' + model.day : model.day}`;
  }
 // randevu saatlerini getiriyor 
  getAppointmentHour()
  {
    if ( this.selectedDepartment && this.selectedDoctor && this.model)
    {
      let formattedDate: string = this.formatDate(this.model)
      this.doctorservice.getAppointmentHour(Number(this.selectedDoctor),formattedDate).subscribe(
        (data:AppointmentStatus[])=>
        {
          this.appointmentHours = data;
          
        });
    }
    else{
      alert("Eksik veri")
    }
  }
  isModalVisible = false;

  showModal(hour: string) {
    this.selectedDoctorData = this.doctors.find(doctor => doctor.doctor_id === Number(this.selectedDoctor));
    this.selectedTime = hour
    this.isModalVisible = true;
  }
  closeModal() {
    this.isModalVisible = false;
  }
  saveAppointment()
  {
    
    let formattedDate = ''
    if (this.model && this.model.year && this.model.month && this.model.day) {
      formattedDate = this.formatDate(this.model);
    }
    if ( this.patient?.id && this.selectedDoctorData?.doctor_id)
      {
      this.doctorservice.saveAppointment(this.patient?.id,formattedDate,this.selectedTime,Number(this.selectedDepartment),this.selectedDoctorData?.doctor_id).subscribe(
        (response: { message: string }) => { // Yanıtı nesne olarak bekliyoruz
          if (response.message == "Success") {  
            
            this.getAppointmentHour()
          } 
        else{
          alert("Bir hata oluştu");
          }
        },
        (error) => {
        console.error("Hata Detayı:", error);
        }
        );
        this.isModalVisible = false;
      }
    
  }


}
