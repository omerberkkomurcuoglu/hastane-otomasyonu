namespace ServerApp.Models
{
    public class Doctor
    {
        public long doctor_id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string dateOfBirth { get; set; }
        public string gender { get; set; }
        public string contactNumber { get; set; }
        public string citizenshipNo { get; set; }
        public string department_name { get; set; }
        public int age { get; set; }
    }
    public class DoctorRegistration
    {
        public Doctor doctor { get; set; }
        public LoginRequestD loginRequestReg { get; set; }
    }
    public class Department
    {
        public long department_id { get; set; }
        public string department { get; set; }
    }
    public class DoctorSummary
    {
        public long doctor_id { get; set; }
        public string doctor_name { get; set; }
        public string doctor_lastname { get; set; }
    }
    public class AppointmentStatus
    {
        public string time { get; set; }
        public int status { get; set; }
    }
    public class AppointmentHours
    {
        public long id { get; set; }
        public string date { get; set; }
    }

    public class AppointmentRequest
    {
        public long patient_id { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public long department_id { get; set; }
        public long doctor_id { get; set; }

    }
    public class LoginRequestD
    {
        public string CitizenshipNo { get; set; }
        public string Password { get; set; }
    }
    public class ExaminationInfo
    {
        public long log_id { get; set; }

        public int patient_no { get; set; }
        public string patient_name { get; set; }
        public string patient_lastname { get; set; }
        public string gender { get; set; }
        public string dateofbirth { get; set; }

        public string age { get; set; }
        public string contactnumber { get; set; }
        public string citizenshipno{ get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public string department_name { get; set; }

    }
    public class BloodTests 
    {
        public long id { get; set; }
        public string test_name { get; set; }

    }
    public class RequestBloodTest
    {
        public long id {  get; set; }
        public string testname { get; set; }

    }
    public class ReportRequest
    {
        public long log_id { get; set; }

        public long doctor_id { get; set; }

        public string disease_name { get; set; }

        public string details { get; set; }
    }

    public class DeleteDoctorRequest
    {
        public long admin_id { get; set; }
        public long id { get; set; }
    }

}