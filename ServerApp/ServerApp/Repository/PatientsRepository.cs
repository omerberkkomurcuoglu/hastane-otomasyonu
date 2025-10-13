using ServerApp.Models;
using System.Data.SqlClient; // nuget ile yükledim öyle çalıştı 
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Globalization;
namespace ServerApp.Repository
{
    public class PatientsRepository : IPatientsRepository
    {
        private string connectUrl;
        private List<Patient> patientsList = new List<Patient>();
        private List<Medicines> medicineList = new List<Medicines>();
        private List<BloodTestResult> bloodtestresult_list = new List<BloodTestResult>();
        private List<AppointmentReq> appointments_list = new List<AppointmentReq>();
        private List<Diseases> diseases_list = new List<Diseases>();
        
        public PatientsRepository()
        {
            connectUrl = "Data Source=OMER\\MSSQLSERVER01;Initial Catalog=hospitalDb;Integrated Security=True;Encrypt=False";
        }
        // Tüm hastaları yaşları ile birlikte döndürüyor
        public IEnumerable<Patient> GetAllPatients()
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "Select *,dbo.CalculateAge(dateofbirth) as Age from PatientsData";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                patientsList.Add(new Patient
                {
                    id = (long)reader["patient_no"],
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    gender = reader["gender"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    age = (int)reader["age"]
                });
            }
            conn.Close();
            return patientsList;
        }
        // Kimlik no ve parolaya Hastayı döndürüyor
        public Patient verifyPatient(string citizenshipNo, string password)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // Burada databaseden mevcut parolayı alıyor 
            string query = "SELECT li.password FROM PatientsData AS p JOIN PatientsLogin AS li ON p.citizenshipNo = li.citizenshipNo WHERE p.citizenshipNo = @citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipNo);
            string dbPassword = cmd.ExecuteScalar() as string;
            // Eğer database deki şifre ile girilen şifre aynıysa Hastayı getiriyor
            if (verify(dbPassword, password))
            {

                return getPatient(citizenshipNo);
            }
            return null;
        }
        public bool verify(string postPassword, string password)
        {
            if (postPassword == password)
            {
                return true;
            }

            return false;
        }
        // Databaseden kimlik numarasına göre hastayı getiriyor 
        public Patient getPatient(string citizenshipNo)
        {
            SqlConnection con = new SqlConnection(connectUrl);
            con.Open();
            string query = "select *,dbo.CalculateAge(dateofbirth) as Age from [dbo].[PatientsData] where [citizenshipNo] =@citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipNo);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Patient patient = new Patient
                {
                    id = (long)reader["patient_no"],
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    gender = reader["gender"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    age = (int)reader["age"]
                };
                return patient;
            }
            return null;

        }
        // Database e Hasta ekliyoruz
        public void addPatient(PatientRegistration registration)
        {
            
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();

            
            DateTime dateTime = DateTime.Parse(registration.patient.dateOfBirth);


            // Hasta verisini ekle
            string patientQuery = "Insert Into PatientsData (name, lastname, gender, dateofbirth, contactnumber, citizenshipno) Values (@FirstName, @LastName,@Gender, @DateOfBirth , @ContactNumber, @CitizenshipNo)";
            SqlCommand patientCmd = new SqlCommand(patientQuery, conn);
            patientCmd.Parameters.AddWithValue("@FirstName", registration.patient.firstName);
            patientCmd.Parameters.AddWithValue("@LastName", registration.patient.lastName);
            patientCmd.Parameters.AddWithValue("@Gender", registration.patient.gender);
            patientCmd.Parameters.AddWithValue("@DateOfBirth", dateTime);
                     
            patientCmd.Parameters.AddWithValue("@ContactNumber", registration.patient.contactNumber);
            patientCmd.Parameters.AddWithValue("@CitizenshipNo", registration.patient.citizenshipNo);

            // Veritabanına hasta kaydını ekle
            patientCmd.ExecuteNonQuery();

            // Yeni hasta kaydının ID'sini al
            string query = "Select patient_no from PatientsData where citizenshipno = @CitizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CitizenshipNo", registration.patient.citizenshipNo);
            SqlDataReader reader = cmd.ExecuteReader();

            long patient_no = 0;
            if (reader.Read())
            {
                patient_no = Convert.ToInt64(reader["patient_no"]); 
            }

            reader.Close();  

            // Kullanıcı girişi bilgilerini ekle
            string regQuery = "Insert Into PatientsLogin (citizenshipNo, password, patient_no) Values (@CitizenshipNo, @Password, @Patient_no)";
            SqlCommand regCmd = new SqlCommand(regQuery, conn);
            regCmd.Parameters.AddWithValue("@CitizenshipNo", registration.loginRequestReg.CitizenshipNo);
            regCmd.Parameters.AddWithValue("@Password", registration.loginRequestReg.Password);
            regCmd.Parameters.AddWithValue("@Patient_no", patient_no);  // reader'dan alınan patient_no'yu ekleyin

            // Kullanıcı kaydını ekle
            regCmd.ExecuteNonQuery();

            // Bağlantıyı kapatmayı unutmayın
            conn.Close();
        }
        
        // İlaçlar listesine göre Reçete ekliyoruz 
        public void addPrescription(Medicines[] medicines)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // Burada medicines listesinde hangi Examinationsa bağlı olduğunu anlamak için log_id verisinden
            // Examinations_id verisine ulaşıyoruz 
            long log_id = medicines[0].log_id;
            string query = "select examination_id from Examinations where log_id = @Log_id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Log_id", log_id);
            long examination_no = 0;
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                examination_no = (long)reader["examination_id"];
            }
            reader.Close();

            // Ve ardından aldığımız examination_id ile diğer bilgileri kullanarak her ilaç için 
            // Prescription tablosuna veri ekliyoruz
            foreach (var medicine in medicines)
            {

                string query1 = "Insert into Prescription (examination_id,medicine_name,dosage,duration) values (@Examination_id,@Medicine_name,@Dosage,@Duration)";
                SqlCommand insertCmd = new SqlCommand(query1, conn);
                insertCmd.Parameters.AddWithValue("@Examination_id", examination_no);
                insertCmd.Parameters.AddWithValue("@Medicine_name", medicine.name);
                insertCmd.Parameters.AddWithValue("@Dosage", medicine.dosage);
                insertCmd.Parameters.AddWithValue("@Duration", medicine.duration);
                insertCmd.ExecuteNonQuery();
            }
            conn.Close();


        }
        // Kimlik numarasına göre Kişiye ait olan ilaçları getiriyoruz
        public IEnumerable<Medicines> getMedicines(long citizenshipNo)
        {
            // 
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select M.patient_no,M.medicine_name,M.dosage,M.duration from Medicines As M join PatientsData as P on  P.patient_no = M.patient_no where  P.citizenshipno = @Citizenshipno";
            SqlCommand cmd = new  SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Citizenshipno", citizenshipNo);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                medicineList.Add(new Medicines
                {
                    
                    log_id = (long)reader["patient_no"],
                    name = reader["medicine_name"].ToString(),
                    dosage = reader["dosage"].ToString(),
                    duration = reader["duration"].ToString(),
                    
                });
            }
            conn.Close();
            return medicineList;
        }
        // Hastanın id sine göre kan testi sonuçlarını getiriyor
        public IEnumerable<BloodTestResult> getBloodTestResultById(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "exec ShowBloodTestResultByPatientNo @Patient_no =@patient_no";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@patient_no", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                bloodtestresult_list.Add(new BloodTestResult
                {
                    labtest_no = (long)reader["labtest_no"],
                    test_name = reader["test_name"].ToString(),
                    result = (double)reader["result"],
                    request_date = reader["request_date"].ToString(),
                    indicator = (int)reader["indicator"],
                    range = reader["range"].ToString()


                });
            }
            conn.Close();
            return bloodtestresult_list;
        }
        // Hasta id sine göre Mevcut randevuları getiriyoruz
        public IEnumerable<AppointmentReq> getAppointmentsByPatientId(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "SELECT  * FROM getAppointmentByPatientId(@id)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                appointments_list.Add(new AppointmentReq
                {
                    patient_no = (long)reader["patient_no"],
                    appointment_no = (long)reader["appointment_no"],
                    doctor_name = reader["doctor_name"].ToString(),
                    doctor_lastname = reader["doctor_lastname"].ToString(),
                    department = reader["department_name"].ToString(),
                    date= reader["date"].ToString(),
                    time = reader["time"].ToString(),
                    log_date = reader["log_date"].ToString(),
                    status = (int)reader["status"],


                });
            }
            conn.Close();
            return appointments_list;
        }
        // Randevu id sine göre Appointment tablosundan randevu siliyoruz
        public void deleteAppointmentById(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "delete from Appointment where appointment_no = @Appointment_no";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Appointment_no", id);
            cmd.ExecuteNonQuery();
            conn.Close();

        }
        // Hasta id sine göre Diseases tablosundan hastalıkları alıyoruz
        public IEnumerable<Diseases> getDiseasesById(long id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select * from Diseases where patient_no =@Id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                diseases_list.Add(new Diseases
                {
                    patient_no = (long)reader["patient_no"],
                    
                    diseases_name = reader["disease_name"].ToString(),
                    details = reader["details"].ToString(),
                    report_date = reader["report_date"].ToString()                 


                });
            }

            return diseases_list;
        }
        // 
        public void updatePatientInfo(long admin_id,Patient patient)
        {     
            // Kimlik numarasına göre Hastayı alıyor     
            var patientInfo = getPatient(patient.citizenshipNo);

            if (patientInfo != null)
            {
                SqlConnection conn = new SqlConnection(connectUrl);               
                conn.Open();
                
                // Update queryisi oluşturuyor 
                string updateQuery = "UPDATE [dbo].[PatientsData] SET ";

                List<string> updateFields = new List<string>();
                // Database deki veriler ile değişen verileri karşılaştırıp sorgularının devamını listeye ekliyor    
                if (patientInfo.firstName != patient.firstName)
                    updateFields.Add($"name = '{patient.firstName}'");
                if (patientInfo.lastName != patient.lastName)
                    updateFields.Add($"lastname = '{patient.lastName}'");
                if (patientInfo.dateOfBirth != patient.dateOfBirth)
                    updateFields.Add($"dateofbirth = '{patient.dateOfBirth}'");
                if (patientInfo.gender != patient.gender)
                    updateFields.Add($"gender = '{patient.gender}'");
                if (patientInfo.contactNumber != patient.contactNumber)
                    updateFields.Add($"contactnumber = '{patient.contactNumber}'");
                // eğer bir fark varsa querye listedeki elemanları join ile ekliyor
                if (updateFields.Count > 0)
                {
                    updateQuery += string.Join(", ", updateFields);
                    updateQuery += " WHERE citizenshipNo = @citizenshipNo";

                    // Güncelleme işlemini yapıyor 
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@citizenshipNo", patient.citizenshipNo);
                        
                    cmd.ExecuteNonQuery();
                    // Burda yapılan güncelleme işlemini AdminActions tablosuna Update olarak ekliyor 
                    string insertActionQuery = "insert into AdminActions (admin_no,action_type,target_table,target_id,action_date) values (@admin_no,@action_type,@target_table,@target_id,GETDATE())";
                    SqlCommand logCmd = new SqlCommand(insertActionQuery, conn);
                    logCmd.Parameters.AddWithValue("@admin_no", admin_id);
                    logCmd.Parameters.AddWithValue("@action_type", "Update");
                    logCmd.Parameters.AddWithValue("@target_table", "PatientsData");
                    logCmd.Parameters.AddWithValue("@target_id", patient.id);
                    logCmd.ExecuteNonQuery();

                }
                conn.Close();
                
            }
        }



    }
}
