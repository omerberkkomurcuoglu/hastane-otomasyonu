import { last } from "rxjs";
import { loginRequestRegr } from "./patient";

export class Doctor{
    doctor_id: number;               // Hasta kimliği
    firstName: string;        // Hasta adı
    lastName: string;         // Hasta soyadı
    dateOfBirth: string;              // Hasta yaşı
    gender: string;           // Hasta cinsiyeti
    contactNumber: string;    // Hasta tel no
    citizenshipNo : string;    // Vatandaşlık no
    department_name : string;
    age : number;
    constructor(id: number,firstName: string,lastName: string,dateofbirth: string,gender: string,
        contactNumber: string,citizenshipNo : string,department_name : string,age:number)
        {
            {
            this.doctor_id = id;
            this.firstName = firstName;
            this.lastName = lastName;
            this.dateOfBirth = dateofbirth;
            this.gender = gender;
            this.contactNumber = contactNumber;
            this.citizenshipNo = citizenshipNo;
            this.department_name = department_name;
            this.age= age;
            }
        }

}
export class Department{
    department_id : number;
    department : string;
    constructor(department_id:number,department:string)
    {
        this.department_id =department_id;
        this.department = department;
    }
}
export class DoctorSummary {
    doctor_id: number;
    doctor_name : string;
    doctor_lastname : string;
    constructor(id:number,name:string,lastname:string)
    {
        this.doctor_id = id;
        this.doctor_name  = name;
        this.doctor_lastname = lastname;
    }
}
export class AppointmentStatus
{
    time :string;
    status:number;
    constructor(time:string,status:number)
    {
        this.time = time;
        this.status = status;
    }
                                                                    
}
export class ExamInfo
{
    log_id: number;
    patient_no :number;              
    patient_name: string;        
    patient_lastname: string;
    gender: string;      
    dateofbirth: string;                         
    contactnumber: string;   
    citizenshipno : string;
    date : string;
    time : string; 
    department_name : string;
    age : string;
    
    

    constructor(log_id: number,patient_no:number,patient_name: string,patient_lastname: string,dateofbirth: string,gender: string,
        contactNumber: string,citizenshipNo : string,department_name : string,date:string,time:string,age:string)
        {
            {
            this.log_id = log_id;
            this.patient_no = patient_no;
            this.patient_name = patient_name;
            this.patient_lastname = patient_lastname;
            this.dateofbirth = dateofbirth;
            this.gender = gender;
            this.contactnumber = contactNumber;
            this.citizenshipno = citizenshipNo;
            this.department_name = department_name;
            this.date = date;
            this.time = time;
            this.age = age;
            }
        }
}
  
export class BloodTestNameList
{
  id:Number;
  test_name:string;
  constructor(id:Number,test_name:string)
  {
    this.id = id,
    this.test_name = test_name
  }
}
export class  RegisterData
{ 
  doctor : Doctor;
  loginRequestReg : loginRequestRegr;
  
  constructor(doctor:Doctor,loginRequestReg:loginRequestRegr)
  {
    this.doctor = doctor;
    this.loginRequestReg = loginRequestReg;
  }

}