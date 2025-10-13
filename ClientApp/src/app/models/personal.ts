import { loginRequestRegr } from "./patient";

export class Personal{
    id: number;
  department: string;
    department_name : string;       
    firstName: string;       
    lastName: string;
    gender: string;         
    dateOfBirth: string;                                
    contactNumber: string;   
    citizenshipNo : string;    
    age: number
    constructor(id: number,department:string,firstName: string,lastName: string,dateofbirth: string,gender: string,
        contactNumber: string,citizenshipNo : string,department_name : string,age:number)
        {
            {
            this.id = id;
            this.department = department;
            this.department_name = department_name;
            this.firstName = firstName;
            this.lastName = lastName;
            this.gender = gender;
            this.dateOfBirth = dateofbirth;           
            this.contactNumber = contactNumber;
            this.citizenshipNo = citizenshipNo;
            this.age = age;
           
            }
        }

}
export class Appointments
{
  appointment_no:number;
  patient_no : number;
  patient_name :string;
  patient_lastname :string;
  date: string;
  time: string;
  department_name: string;
  doctor_no : number;  
  doctor_name : string;
  doctor_lastname : string;
  constructor(app_no:number,patient_no:number,patient_name:string,patient_lastname :string,date:string,time:string,department_name: string,doctor_no:number,doctor_name : string,doctor_lastname : string)
  {
    this.appointment_no = app_no,
    this.patient_no = patient_no,
    this.patient_name =patient_name,
    this.patient_lastname = patient_lastname,
    this.date = date,
    this.time  = time,
    this.department_name = department_name,
    this.doctor_no = doctor_no,
    this.doctor_name = doctor_name,
    this.doctor_lastname = doctor_lastname
    
  }
}

export  class ExaminationStatus
{
    examination_id :number;
    appointment_no:number ;
    patient_name:string;
    patient_lastname:string;
    date :string;
    time :string;
    doctor_name:string;
    doctor_lastname :string;
    status :number;
     constructor(ex_id:number,app_no:number,p_name:string,p_lastname:string,date:string,time:string,d_name:string,d_lastname:string,status:number)
     {
      this.examination_id= ex_id,
      this.appointment_no=app_no,
      this.patient_name= p_name,
      this.patient_lastname = p_lastname,
      this.date=date,
      this.time = time,
      this.doctor_name = d_name,
      this.doctor_lastname = d_lastname,
      this.status = status
     }

}
export class BloodTest
{
  test_id:number;
  test_type:number;
  test_details:string;
  constructor(test_id:number,test_type:number,test_details:string)
  {
    this.test_id = test_id,
    this.test_type= test_type,
    this.test_details = test_details
  }

}
export class  RegisterData
{ 
  personal : Personal;
  loginRequestReg : loginRequestRegr;
  personalT : string
  constructor(personal:Personal,loginRequestReg:loginRequestRegr,personalT:string)
  {
    this.personal = personal;
    this.loginRequestReg = loginRequestReg;
    this.personalT = personalT
  }

}

export interface PatientInfo {
  totalPatients: number;
  averageAge: number;
  malePatients: number;
  femalePatients: number;
}

export interface DoctorInfo {
  departmentName: string;
  totalDoctors: number;
}

export interface StaffInfo {
  role: string;
  totalCount: number;
}

export interface AppointmentInfo {
  appointmentDate: string; 
  totalAppointments: number;
}

export interface HospitalManagementData {
  patients: PatientInfo;
  doctors: DoctorInfo[];
  staff: StaffInfo[];
  appointments: AppointmentInfo[];
}

