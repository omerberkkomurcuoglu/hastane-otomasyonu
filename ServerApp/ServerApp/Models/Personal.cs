using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace ServerApp.Models
{
    public class Personal
    {
        public long id {  get; set; }
        public string department_name { get; set; }
        public string department { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string gender { get; set; }
        public string dateOfBirth { get; set; }
        public string contactNumber { get; set; }
        public string citizenshipNo { get; set; }
        public int age { get; set; }

    }
    public class PersonalRegistration
    {
        public Personal personal { get; set; }
        public LoginRequest loginRequestReg { get; set; }
        public string personalT { get; set; } // Bu alanı ekleyin

        public long  adminId { get; set; }
    }


    public class LoginRequestP
    {
        public string CitizenshipNo { get; set; }
        public string Password { get; set; }
    }
    
    public class AppointmentsRequestBySecretary
    {
        public long secretary_id { get; set; } 
        public string date { get; set; }

    }
    public class Appointments
    {
        public long appointment_no { get; set; }         
        public long patient_no { get; set; }
        public string patient_name { get; set; }
        public string patient_lastname { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string department_name { get; set; }
        public long doctor_no { get; set; }
        public string doctor_name { get; set; }
        public string doctor_lastname { get; set; }
    }
    public class DepartmentRequest
    {
        public string DepartmentName { get; set; }
    }
    public class startExamRequest
    {
        public long appointment_no { get; set; }
        public long  secretary_id { get; set; }
    }
    public class ExaminationStatus
    {
        public long examination_id { get; set; }
        public long appointment_no { get; set; }
        public string patient_name { get; set; }
        public string patient_lastname { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string doctor_name { get; set; }
        public string doctor_lastname { get; set; }
        public int status { get; set; }

    }
    public class BloodTest
    {
        public long test_id { get; set; }

        public long test_type { get; set; }

        public string test_details { get; set; }

    }
    public class BloodTestDto
    {
        public long Id { get; set; }
        public string Test { get; set; }
    }
    public class PersonalRequest
    {
        public string personalType { get; set; }
    }


    public class PatientInfo
    {
        public int TotalPatients { get; set; }
        public int AverageAge { get; set; }
        public int MalePatients { get; set; }
        public int FemalePatients { get; set; }
    }
    public class DoctorInfo
    {
        public string DepartmentName { get; set; }
        public int TotalDoctors { get; set; }
    }
    public class StaffInfo
    {
        public string Role { get; set; }
        public int TotalCount { get; set; }
    }

    public class AppointmentInfo
    {
        public string AppointmentDate { get; set; }
        public int TotalAppointments { get; set; }
    }
    public class HospitalManagementData
    {
    public PatientInfo Patients { get; set; }
    public List<DoctorInfo> Doctors { get; set; }
    public List<StaffInfo> Staff { get; set; }
    public List<AppointmentInfo> Appointments { get; set; }
    }



}
