import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { AppointmentsP, Diseases, LabResult, Patient, RegisterData } from '../models/patient';
import { MedicineInfo } from '../models/medicines';

@Injectable({
  providedIn: 'root'
})
export class PatientService {
  portUrl:string = "https://localhost:5000/"
  patient: Patient | null = null;  
  constructor(private httpclient: HttpClient) {
    // localStorage'dan patient verisini al, varsa
    const savedPatient = localStorage.getItem('patient');
    this.patient = savedPatient ? JSON.parse(savedPatient) : null;
  }
  fetchPatients(): Observable<Patient[]> {
    return this.httpclient.get<Patient[]>(this.portUrl + 'api/Patients');
  }
  verifyPassword(citizenshipNo:string,password:string){
    const data  = {citizenshipNo,password}; // vatandaşlık numarası ve parolayı json olarak post yollayan bir fonksiyon yazdık 
    return this.httpclient.post<Patient>(this.portUrl + 'api/Patients', data);
  }
  addPatient(registerData:  RegisterData):Observable<{ message: string }>
  { 
    const data = registerData;
    return this.httpclient.post<{ message: string }>(this.portUrl +"api/Patients/add",data);
  }
  setPatient(patient: Patient): void {
    this.patient = patient;
    console.log(this.patient);
    localStorage.setItem('patient', JSON.stringify(patient));
  }
  logout(): void {
    this.patient = null;
    localStorage.removeItem('patient');
    localStorage.removeItem('control'); 
    localStorage.clear();

  }
  getMedicines(citizenshipNo:number)
  {
    return this.httpclient.post<MedicineInfo[]>(this.portUrl +"api/Patients/getMedicines",citizenshipNo);
  }
  getBloodTestResult(patient_no:number):  Observable<LabResult[]>
  {
    return this.httpclient.post<LabResult[]>(this.portUrl + 'api/Patients/getLabResult',patient_no);
  }
  getAppointmentsById(patient_no:number):  Observable<AppointmentsP[]>
  {
    return this.httpclient.post<AppointmentsP[]>(this.portUrl + 'api/Patients/getAppointments',patient_no);
  }
  deleteAppointmentById(appointment_no:number)
  {
    return this.httpclient.post<{ message: string}>(this.portUrl + 'api/Patients/deleteAppointment',appointment_no);
  }
  getDiseasesById(id:number)
  {
    return this.httpclient.post<Diseases[]>(this.portUrl + 'api/Patients/getDiseases',id);
  }
  updatePatient(id: number, adminId: number, patient: Patient) {
    return this.httpclient.put<{ message: string }>(`${this.portUrl}api/Patients/${id}?admin_id=${adminId}`, patient);
}

  
  
}


