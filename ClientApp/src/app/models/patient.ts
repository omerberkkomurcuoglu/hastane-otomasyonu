import { NonNullableFormBuilder } from "@angular/forms";
import { SafeResourceUrl } from "@angular/platform-browser";
import { last } from "rxjs";

export class Patient {
    id: number;               // Hasta kimliği
    firstName: string;        // Hasta adı
    lastName: string;         // Hasta soyadı
    dateOfBirth: string;      // Hasta yaşı
    gender: string;           // Hasta cinsiyeti
    contactNumber: string;    // Hasta tel no
    citizenshipNo : string;   // Vatandaşlık no  
    age: number
    constructor(
      id: number,
      firstName: string,
      lastName: string,
      dateofbirth: string,
      gender: string,
      contactNumber: string,
      citizenshipNo : string,
      age : number
    ) {
      this.id = id;
      this.firstName = firstName;
      this.lastName = lastName;
      this.dateOfBirth = dateofbirth;
      this.gender = gender;
      this.contactNumber = contactNumber;
      this.citizenshipNo = citizenshipNo;
      this.age = age;
      
    }
  }
export class loginRequestRegr{
  citizenshipNo : string;
  password : string;
  constructor(citizenshipNo: string,password: string)
  {
    this.citizenshipNo = citizenshipNo;
    this.password = password;
  }
}

export class  RegisterData
{ 
  patient : Patient;
  loginRequestReg : loginRequestRegr;
  constructor(patient:Patient,loginRequestReg:loginRequestRegr)
  {
    this.patient = patient;
    this.loginRequestReg = loginRequestReg;
  }

}
export class LabResult
{
  labtest_no:number;
  test_name:string;
  result:number;
  request_date:string;
  indicator:number;
  range:string;
  constructor(no:number,name:string,result:number,date:string,ind:number,range:string)
  {
    this.labtest_no = no,
    this.test_name= name,
    this.result =result,
    this.request_date=date,
    this.indicator = ind,
    this.range= range
  }
}
export class AppointmentsP
{
  patient_no: number;
  appointment_no:  number;
  doctor_name: string;
  doctor_lastname: string;
  department: string;
  date: string;
  time: string;
  log_date: string;
  status: number;
  constructor(p_no:number,a_no:number,name:string,lname:string,department:string,date:string,time:string,
    log_date:string,status:number)
    {
      this.patient_no = p_no,
      this.appointment_no = a_no,
      this.doctor_name = name,
      this.doctor_lastname = lname,
      this.department = department,
      this.date= date,
      this.time = time,
      this.log_date = log_date,
      this.status= status
      
    }
}
export class Diseases 
{
  patient_no:number;
  diseases_name:string;
  details:string;
  report_date:string;
  constructor(p_no:number,name:string,details:string,date:string)
  {
    this.patient_no = p_no,
    this.diseases_name = name,
    this.details = details,
    this.report_date =date
  }
}






  