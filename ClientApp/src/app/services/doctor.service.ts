import { Injectable } from '@angular/core';
import { AppointmentStatus, BloodTestNameList, Department,Doctor,DoctorSummary, ExamInfo, RegisterData} from '../models/doctor';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SafeResourceUrl } from '@angular/platform-browser';
import { SwitchService } from './switch.service';
import { MedicineInfo } from '../models/medicines';
@Injectable({
  providedIn: 'root'
})
export class DoctorService {
  portUrl:string = "https://localhost:5000/"
  departments: Department | null=null;
  doctor : DoctorSummary | null = null;
  appointmentHours : AppointmentStatus | null = null;
  doctor_info : Doctor  | null = null;
  doctors : Doctor[] = [];
  constructor(private httpclient: HttpClient) {
    const savedDoctor = localStorage.getItem('doctor');
    this.doctor_info = savedDoctor ? JSON.parse(savedDoctor) : null;
   }
  
  verifyPassword(citizenshipNo:string,password:string){
    const data  = {citizenshipNo,password}; // vatandaşlık numarası ve parolayı json olarak post yollayan bir fonksiyon yazdık 
    return this.httpclient.post<Doctor>(this.portUrl + 'api/Doctor', data);
  }
  setDoctor(doctor: Doctor): void {
    this.doctor_info= doctor;
    localStorage.setItem('doctor', JSON.stringify(doctor));
   
  }
  logout(): void {
    this.doctor_info = null;
    localStorage.removeItem('doctor');
    localStorage.removeItem('control'); 
    localStorage.clear();

  }
  fetchDepartment(): Observable<Department[]>
  {
    return this.httpclient.get<Department[]>(this.portUrl + 'api/Doctor/Department');
  }
  fetchDoctorById(select:number): Observable<DoctorSummary[]>
  {
    return this.httpclient.post<DoctorSummary[]>(this.portUrl +'api/Doctor/Department',select) 
  }
  getAppointmentHour(id:number,date:string): Observable<AppointmentStatus[]>
  {
    return this.httpclient.post<AppointmentStatus[]>(this.portUrl +'api/Doctor/Hours',{id,date}) 
  }
  saveAppointment(id:number,date:string,time:string,department_id:number,doctor_id:number):Observable<{ message: string }>
  {
    var appointment = {
      patient_id:id,
      date:date,
      time:time,
      department_id:department_id,
      doctor_id:doctor_id
    }
    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Doctor/Appointment',appointment)
  }
  getExamByDoctorId(doctor_id:number)
  {
    return this.httpclient.post<ExamInfo>(this.portUrl +'api/Doctor/GetExam',doctor_id)
  }
  writePrescription(medicineList: MedicineInfo[])
  {
    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Patients/Prescription',medicineList)
  }
  getBloodTestName(): Observable<BloodTestNameList[]>
  {
    return this.httpclient.get<BloodTestNameList[]>(this.portUrl + 'api/Doctor/BloodTests');
  }
  requestBloodTest(testname:string,id:number)
  {
    return this.httpclient.post<{message: string}>(this.portUrl +'api/Doctor/BloodTests',{id,testname});
  }
  writeReport(log_id:number,doctor_id:number,disease_name:string,details:string)
  {
    var report = {
      log_id:log_id,
      doctor_id:doctor_id,
      disease_name:disease_name,
      details:details
    }
    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Doctor/Report',report)
  }
  fetchDoctors(): Observable<Doctor[]> {
      return this.httpclient.get<Doctor[]>(this.portUrl + 'api/Doctor');
  }
  updateDoctor(id: number,admin_id : number, doctor: Doctor) {     
      return this.httpclient.put<{ message: string }>(`${this.portUrl}api/Doctor/${id}?admin_id=${admin_id}`, doctor);
  }
  addDoctor(registerData: RegisterData, admin_id: number): Observable<{ message: string }> {
    const data = {
      doctor: registerData.doctor,
      loginRequestReg: registerData.loginRequestReg
    };
    
    return this.httpclient.post<{ message: string }>(`${this.portUrl}api/Doctor/add?admin_id=${admin_id}`, data);
  }
  deleteDoctor(admin_id:number,id:number)
  {
    var body = {
      admin_id : admin_id,
      id : id
    }
    console.log(body)

    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Doctor/Delete',body);
  }
  
}
