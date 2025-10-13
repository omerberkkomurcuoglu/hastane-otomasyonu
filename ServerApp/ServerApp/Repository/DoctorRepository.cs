using ServerApp.Models;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;

namespace ServerApp.Repository
{
    public class DoctorRepository : IDoctorRepository
    {
        private string connectUrl;
        private List<Department> department_list= new List<Department>();
        private List<DoctorSummary> doctorsummaries_list = new List<DoctorSummary>();
        private List<AppointmentStatus> appointmentstatus_list = new List<AppointmentStatus>();
        private List<BloodTests> bloodtests_list = new List<BloodTests>();
        private List<Doctor> doctor_list= new List<Doctor>();
        public DoctorRepository()
        {
            connectUrl = "Data Source=OMER\\MSSQLSERVER01;Initial Catalog=hospitalDb;Integrated Security=True;Encrypt=False";
        }
        // Tüm Doctorları Getiriyor ve Liste Halinde Döndürüyor
        public IEnumerable<Doctor> GetAllDoctor()
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "Select * From DoctorDataView";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                doctor_list.Add(new Doctor
                {
                    doctor_id = (long)reader["doctor_no"],
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    gender = reader["gender"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    age = (int)reader["age"]
                });
            }
            conn.Close();
            return doctor_list;
        }

        // Bütün bölümleri databaseden alıp bir listeye ekliyor ve bu listeyi geri döndürüyor
        public  IEnumerable<Department> GetAllDepartment()
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "Select * from Department";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                department_list.Add(new Department
                {
                    department_id = (long)reader["department_id"],
                    department = reader["department_name"].ToString()
                });
            }
            conn.Close();
            return department_list;
        }
        // Aldığı department_id verisine göre o bölümdeki doktorların kısa bir özet infosunu geri döndürüyor 
        public IEnumerable<DoctorSummary> GetDoctorById(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select doctor_no,name,lastname from DoctorData where department_id = @Department_id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Department_id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) 
            {
                doctorsummaries_list.Add(new DoctorSummary
                {
                    doctor_id = (long)reader["doctor_no"],
                    doctor_name = reader["name"].ToString(),
                    doctor_lastname = reader["lastname"].ToString()
                });
            }
            conn.Close();
            return doctorsummaries_list;

        }
        // Doktor_id si ve date e göre o gündeki appointmentstatusu bir sp kullanarak geri döndürüyor   (+1 sp)
        public IEnumerable<AppointmentStatus> GetAppointmentHours(long id, string date)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();

            DateTime dateTime = DateTime.Parse(date);

            string query = "EXEC [dbo].[GetAvailableAppointments] @date = @Date, @doctor_no =@Doctor_no";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Date", dateTime);
            cmd.Parameters.AddWithValue("@Doctor_no", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                appointmentstatus_list.Add(new AppointmentStatus
                {
                    time = reader["TimeSlot"].ToString(),
                    status = (int)reader["Status"]
                });
            }
            conn.Close();
            return appointmentstatus_list;

        }
        // appointmentrequest verilerine göre bir randevu oluşturuyor 
        public void createAppointment(AppointmentRequest appointment)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();

            DateTime date = DateTime.Parse(appointment.date);
            TimeSpan timeValue = TimeSpan.Parse(appointment.time);

            string query = "Insert into Appointment(patient_no,[date],[time],department_id,doctor_no) Values(@Patient_no,@Date,@Time,@Department_id,@Doctor_id)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Patient_no", appointment.patient_id);
            cmd.Parameters.AddWithValue("@Date", date);
            cmd.Parameters.AddWithValue("@Time", timeValue);
            cmd.Parameters.AddWithValue("@Department_id", appointment.department_id);
            cmd.Parameters.AddWithValue("@Doctor_id", appointment.doctor_id);

            cmd.ExecuteNonQuery();

        }
        // doctor giriş kontrol işlemi
        public Doctor verifyDoctor(string citizenshipno, string password)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open ();
            string query = "select L.password from DoctorData as D join DoctorLogin as L  on L.citizenshipno = D.citizenshipno where D.citizenshipno = @citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipno);
            string dbPassword = cmd.ExecuteScalar() as string;
            conn.Close();
            if (verify(dbPassword, password))
            {

                return getDoctor(citizenshipno);
            }
            return null;
        }
        // kısaca şifreyi doğruluyor
        public bool verify(string postPassword, string password)
        {
            if (postPassword == password)
            {
                return true;
            }

            return false;

        }
        // kimlik numarasına göre doktoru döndürüyoruz 
        public Doctor getDoctor(string citizenshipno)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // view kullandık 
            string query = "Select * From DoctorDataView Where citizenshipNo =@citizenshipNo";
            SqlCommand  cmd = new SqlCommand (query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipno);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Doctor doctor = new Doctor
                {
                    doctor_id = (long)reader["doctor_no"],
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    gender = reader["gender"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    age = (int)reader["age"]
                };
                return doctor;
            }
            return null;

        }
        //  doctor_id sine göre muayenenin bilgilerini dönduruyoruz !! statusu 1 olan olmalı bunu functionoda kontrol ediyoruz 
        public ExaminationInfo getExamInfo(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // bu functionda status bilgisinin 1 olup olmadığını kontrol ediyoruz 
            string query = "select * from GetCompletedExaminationsFunction(@doctor_id)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@doctor_id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                ExaminationInfo info = new ExaminationInfo
                {
                    log_id = (long)reader["log_id"],
                    patient_no = (int)reader["patient_no"],
                    patient_name = reader["name"].ToString(),
                    patient_lastname = reader["lastname"].ToString(),
                    gender  = reader["gender"].ToString(),
                    dateofbirth = reader["dateofbirth"].ToString(),
                    age = reader["age"].ToString(),
                    contactnumber = reader["contactnumber"].ToString(),
                    citizenshipno = reader["citizenshipno"].ToString(),
                    date = reader["date"].ToString(),
                    time = reader["time"].ToString(),
                    department_name = reader["department_name"].ToString()
                };
                return info;
            }
            return null;
             
        }
        // Databasedeki tüm kan testi türlerini döndürüyor 
        public IEnumerable<BloodTests> GetBloodTests()
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();

            string query = "select blood_test_id,blood_test_name from BloodTestInfo";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                bloodtests_list.Add(new BloodTests
                {
                    id = (long)reader["blood_test_id"],
                    test_name = reader["blood_test_name"].ToString()
                });
            }
            conn.Close();
            return bloodtests_list;
        }
        // Gelen test verilerini LabTests Tablosuna Ekliyor
        public void createBloodTest(RequestBloodTest requestBloodTest)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "insert into LabTests (LabTestType_id,examination_id,test_details) values (1,(select examination_id from Examinations where log_id=@Log_id),@TestDetails)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Log_id", requestBloodTest.id);
            cmd.Parameters.AddWithValue("@TestDetails", requestBloodTest.testname);
            cmd.ExecuteNonQuery();


        }
        // Gelen rapor verlerini Reports Tablosuna Ekliyor
        public void saveReports(ReportRequest report)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "insert into Reports (examination_id,doctor_id,disease_name,details) values ((select examination_id from Examinations where log_id=@Log_id),@Doctor_id,@Disaese_name,@Details)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Log_id", report.log_id);
            cmd.Parameters.AddWithValue("@Doctor_id", report.doctor_id);
            cmd.Parameters.AddWithValue("@Disaese_name", report.disease_name);
            cmd.Parameters.AddWithValue("@Details", report.details);
            cmd.ExecuteNonQuery();

        }
        // Doktor verileri güncelliyor
        public void updateDoctorInfo(long admin_id ,Doctor doctor)
        {
            // Kimlik numarasına göre Doktoru alıyor
            var doctorInfo = getDoctor(doctor.citizenshipNo);

            if (doctorInfo != null)
            {
                SqlConnection conn = new SqlConnection(connectUrl);
                conn.Open();
                // Update queryisi oluşturuyor 
                string updateQuery = "UPDATE [dbo].[DoctorData] SET ";
                
                List<string> updateFields = new List<string>();
                // Database deki veriler ile değişen verileri karşılaştırıp sorgularının devamını listeye ekliyor
                if (doctorInfo.firstName != doctor.firstName)
                    updateFields.Add($"name = '{doctor.firstName}'");
                if (doctorInfo.lastName != doctor.lastName)
                    updateFields.Add($"lastname = '{doctor.lastName}'");
                if (doctorInfo.dateOfBirth != doctor.dateOfBirth)
                    updateFields.Add($"dateofbirth = '{doctor.dateOfBirth}'");
                if (doctorInfo.gender != doctor.gender)
                    updateFields.Add($"gender = '{doctor.gender}'");
                if (doctorInfo.contactNumber != doctor.contactNumber)
                    updateFields.Add($"contactnumber = '{doctor.contactNumber}'");
                 // eğer bir fark varsa querye listedeki elemanları join ile ekliyor
                if (updateFields.Count > 0)
                {
                    updateQuery += string.Join(", ", updateFields);
                    updateQuery += " WHERE citizenshipNo = @citizenshipNo";

                    // Güncelleme işlemini yapıyor
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@citizenshipNo", doctor.citizenshipNo);


                    cmd.ExecuteNonQuery();
                    // Burda yapılan güncelleme işlemini AdminActions tablosuna Update olarak ekliyor 
                    string insertActionQuery = "insert into AdminActions (admin_no,action_type,target_table,target_id,action_date) values (@admin_no,@action_type,@target_table,@target_id,GETDATE())";
                    SqlCommand logCmd = new SqlCommand(insertActionQuery, conn);
                    logCmd.Parameters.AddWithValue("@admin_no", admin_id);
                    logCmd.Parameters.AddWithValue("@action_type", "Update");
                    logCmd.Parameters.AddWithValue("@target_table", "DoctorData");
                    logCmd.Parameters.AddWithValue("@target_id", doctor.doctor_id);
                    logCmd.ExecuteNonQuery();






                }
                conn.Close();

            }
        }
        // Yeni doktor ekliyor 
        public void addDoctor(DoctorRegistration registration, long admin_id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
           
            DateTime dateTime = DateTime.Parse(registration.doctor.dateOfBirth);
            // Önce Doctor Data ya ekliyor 
            string doctorQuery = @"insert into DoctorData (name, lastname, gender, dateofbirth, contactnumber, citizenshipno, department_id) values (@FirstName, @LastName, @Gender, @DateOfBirth, @ContactNumber, @CitizenshipNo, (select department_id from Department where department_name = @Department_name))";

            SqlCommand doctorCmd = new SqlCommand(doctorQuery, conn);
            doctorCmd.Parameters.AddWithValue("@FirstName", registration.doctor.firstName);
            doctorCmd.Parameters.AddWithValue("@LastName", registration.doctor.lastName);
            doctorCmd.Parameters.AddWithValue("@Gender", registration.doctor.gender);
            doctorCmd.Parameters.AddWithValue("@DateOfBirth", dateTime);
            doctorCmd.Parameters.AddWithValue("@ContactNumber", registration.doctor.contactNumber);
            doctorCmd.Parameters.AddWithValue("@CitizenshipNo", registration.doctor.citizenshipNo);
            doctorCmd.Parameters.AddWithValue("@Department_name", registration.doctor.department_name);
        
            doctorCmd.ExecuteNonQuery();
           // Burada doctorlogine şifreyi ekliyor
            string regQuery = @"insert into DoctorLogin (doctor_no, citizenshipno, password) values ((select doctor_no from DoctorData where citizenshipno = @CitizenshipNo), @CitizenshipNo, @Password)";

            SqlCommand regCmd = new SqlCommand(regQuery, conn);
            regCmd.Parameters.AddWithValue("@CitizenshipNo", registration.loginRequestReg.CitizenshipNo);
            regCmd.Parameters.AddWithValue("@Password", registration.loginRequestReg.Password);

         
            regCmd.ExecuteNonQuery();
            // Yaptığı ekleme işlemini AdminActions a Insert olarak ekliyor
            string insertActionQuery = $@"
                        INSERT INTO AdminActions 
                        (admin_no, action_type, target_table, target_id, action_date)
                        VALUES 
                        (@AdminNo, @ActionType, @TargetTable, (select doctor_no from DoctorData where citizenshipno = @CitizenshipNo), GETDATE())";

            using (SqlCommand logCmd = new SqlCommand(insertActionQuery, conn))
            {
                logCmd.Parameters.AddWithValue("@AdminNo", admin_id);
                logCmd.Parameters.AddWithValue("@ActionType", "Insert");
                logCmd.Parameters.AddWithValue("@TargetTable", "DoctorData");
                logCmd.Parameters.AddWithValue("@CitizenshipNo", registration.doctor.citizenshipNo);
                logCmd.ExecuteNonQuery();
            }

            conn.Close();

        }
        // Doktor silme işlemi
        public void deleteDoctor(DeleteDoctorRequest req)
        {
            // Önce login tablosundan sonra data tablosundan doktoru siliyor
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "delete from DoctorLogin where doctor_no = @doctor_no";
            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@doctor_no", req.id);
            cmd.ExecuteNonQuery();
            string query1 = "delete from DoctorData where doctor_no = @doctor_no";
            SqlCommand cmd1 = new SqlCommand(query1, conn);
            cmd1.Parameters.AddWithValue("@doctor_no", req.id);
            cmd1.ExecuteNonQuery();
            // Yaptığı silme işlemini AdminActions a kaydediyor
            string insertActionQuery = "insert into AdminActions (admin_no,action_type,target_table,target_id,action_date) values (@admin_no,@action_type,@target_table,@target_id,GETDATE())";
            SqlCommand logCmd = new SqlCommand(insertActionQuery, conn);
            logCmd.Parameters.AddWithValue("@admin_no", req.admin_id);
            logCmd.Parameters.AddWithValue("@action_type", "Delete");
            logCmd.Parameters.AddWithValue("@target_table", "DoctorData");
            logCmd.Parameters.AddWithValue("@target_id", req.id);
            logCmd.ExecuteNonQuery();


            conn.Close();


        }









    }







}
