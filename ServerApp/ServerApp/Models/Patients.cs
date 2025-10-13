using System.Runtime.CompilerServices;

namespace ServerApp.Models
{
    public class Patient
    {
        public long id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string  dateOfBirth { get; set; }
        public string gender { get; set; }
        public string contactNumber { get; set; }
        public string citizenshipNo { get; set; }
        public int age { get; set; }
   
    }
    public class LoginRequest
    {
        public string CitizenshipNo { get; set; }
        public string Password { get; set; }
    }
    public class PatientRegistration
    {
        public Patient patient { get; set; }
        public LoginRequest loginRequestReg { get; set; }
    }
    public class Medicines
    {
      public long log_id { get; set; }
      public string name { get; set; }
      public string dosage { get; set; }
      public string duration { get; set; }

    }
    public class BloodTestResult
    {
        public long labtest_no { get; set; }
        public string test_name { get; set; }

        public double result { get; set; }
        public string request_date { get; set; }
        public int indicator { get; set; }
        public string range {  get; set; }


    }
    public class AppointmentReq
    {

        public long patient_no { get; set; }
        public long appointment_no { get; set; }
        public string doctor_name { get; set; }
        public string doctor_lastname { get; set; }
        public string department {  get; set; }
        public string date {  get; set; }
        public string time {  get; set; }
        public string log_date { get; set; }
        public int  status { get; set; }

    }
    public class Diseases
    {
        public long patient_no { get; set; }
        public string diseases_name { get; set; }
        public string details { get; set; }
       public string report_date { get; set; }

    }
    
}
