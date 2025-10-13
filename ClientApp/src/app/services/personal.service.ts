import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Personal ,Appointments, ExaminationStatus, BloodTest, RegisterData, HospitalManagementData} from '../models/personal';
import { DoctorSummary } from '../models/doctor';


@Injectable({
  providedIn: 'root'
})
export class PersonalService {
  portUrl:string = "https://localhost:5000/"
  personal: Personal | null= null;
  appointment_list :Appointments | null= null;
  constructor(private httpclient: HttpClient) {
    const savedPersonal = localStorage.getItem('personal');
    this.personal = savedPersonal ? JSON.parse(savedPersonal): null;
  }
  verifyPassword(citizenshipNo:string,password:string){
    const data  = {citizenshipNo,password}; // vatandaşlık numarası ve parolayı json olarak post yollayan bir fonksiyon yazdık 
    return this.httpclient.post<Personal>(this.portUrl + 'api/Personal', data);
  }
  setPersonal(personal:Personal): void{
    this.personal = personal;
    localStorage.setItem("personal",JSON.stringify(personal));
  }
  logout(): void {
    this.personal = null;
    localStorage.removeItem('personal');
    localStorage.removeItem('control'); 
    localStorage.clear();

  }
  getAppointmentsBySecretaryId(secretary_id:number,date:string)
  {
    var data = {
      secretary_id:secretary_id,
      date:date
    };
    return this.httpclient.post<Appointments[]>(this.portUrl + 'api/Personal/Appointments',data);
  }
  getDoctorsByDepartmentName(department_name:string)
  {
    var body = 
    {
      departmentName:department_name
    }
    return this.httpclient.post<DoctorSummary[]>(this.portUrl + 'api/Personal/DoctorsAppointment',body);
  }
  startExamination(appointment_no:number,secretary_id:number)
  {
    var body =
    {
      appointment_no:appointment_no,
      secretary_id:secretary_id
    }
    return this.httpclient.post<ExaminationStatus[]>(this.portUrl +'api/Personal/StartExam',body);
  }
  endExamination(exam_id:number)
  {
    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Personal/EndExam',exam_id);
  }
  getBloodTest(): Observable<BloodTest[]>
  {
    return this.httpclient.get<BloodTest[]>(this.portUrl +'api/Personal/BloodTest')
  }
  saveBloodTest(id:number,test:string)
  {
    return this.httpclient.post<{ message: string }>(this.portUrl +'api/Personal/BloodTest',{id,test});
  }
  fetchPersonal(personal: string) {
    return this.httpclient.post<Personal[]>(this.portUrl + 'api/Personal/PersonalFetch', { personalType: personal });
  }
  updatePersonal(id: number, adminId: number, personal: Personal)
  {
    return this.httpclient.put<{ message: string }>(`${this.portUrl}api/Personal/${id}?admin_id=${adminId}`, personal);
  }
  addPersonal(registerData:  RegisterData,adminId:number):Observable<{ message: string }>
  { 
    const data = {
      personal: registerData.personal,
      loginRequestReg: registerData.loginRequestReg,
      personalT: registerData.personalT,
      adminId: adminId
    };
    return this.httpclient.post<{ message: string }>(this.portUrl +"api/Personal/add",data);
  }
  getData(): Observable<HospitalManagementData>
  {
    return this.httpclient.get<HospitalManagementData>(this.portUrl +'api/Personal/Data')
  }
  
}


