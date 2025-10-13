 using ServerApp.Models;
using System.Data;
using System.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;


namespace ServerApp.Repository
{
    public class PersonalRepository : IPersonalRepository
    {
        private string connectUrl;
        private List<Appointments> appointments_list = new List<Appointments>();

        private List<DoctorSummary> doctorsummary_list = new List<DoctorSummary>();

        private List<BloodTest> bloodtest_list = new List<BloodTest>();
        private List<Personal> personal_list = new List<Personal>();
        private List<ExaminationStatus> exam_list = new List<ExaminationStatus>();
        public PersonalRepository()
        {
            connectUrl = "Data Source=OMER\\MSSQLSERVER01;Initial Catalog=hospitalDb;Integrated Security=True;Encrypt=False";
        }
        // Personel Tipine göre Tüm personelleri getiriyor 
        public IEnumerable<Personal> GetAllPersonal(string personalType)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = $"select * from {personalType}DataView";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                personal_list.Add(new Personal
                {
                    id = (long)reader["personal_no"],
                    department = reader["department"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    gender = reader["gender"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    age = (int)reader["age"]
                });
            }
            conn.Close();
            return personal_list;
        }

        // Kimlik no ve parolaya Personeli döndürüyor
        public Personal verifyPersonal(string citizenshipno, string password)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // Burada giren kişinin kimlik numarasına hangi tabloda varsa o tabloda arama yapıyoruz 
            // Bunun nedeni personel giriş ekranından  sekreter personel ayrıca admininde giriş yapabilmesi
            if (CheckPersonalExist(conn, citizenshipno, "SecretaryData"))
            {
                string dbPassword = GetPasswordFromDatabase(conn, citizenshipno, "SecretaryData", "SecretaryLogin");
                if (verify(dbPassword, password))
                {
                    return getSecretary(citizenshipno);
                }
            }
            else if (CheckPersonalExist(conn, citizenshipno, "LabPersonalData"))
            {
                string dbPassword = GetPasswordFromDatabase(conn, citizenshipno, "LabPersonalData", "LabPersonalLogin");
                if (verify(dbPassword, password))
                {
                    return getLabPersonal(citizenshipno);
                }
            }
            else if (CheckPersonalExist(conn, citizenshipno, "AdminData"))
            {
                string dbPassword = GetPasswordFromDatabase(conn, citizenshipno, "AdminData", "AdminLogin");
                if (verify(dbPassword, password))
                {
                    return getAdmin(citizenshipno);
                }
            }
            return null;
        }
        // Aldığı personeltablosunda yine verilen kimlik numarası değeri varsa true döndürüyor
        private bool CheckPersonalExist(SqlConnection conn, string citizenshipNo, string personalTable)
        {
            string query = $"SELECT * FROM {personalTable} WHERE citizenshipno = @CitizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CitizenshipNo", citizenshipNo);
            SqlDataReader reader = cmd.ExecuteReader();
            bool exists = reader.Read();
            reader.Close();
            return exists;
        }
        // Aldığı logintable tablosundan kimlik değerine göre şfireyi dönduruyor 
        private string GetPasswordFromDatabase(SqlConnection conn, string citizenshipNo, string personalTable, string loginTable)
        {
            string query = $"SELECT L.password FROM {loginTable} AS L JOIN {personalTable} AS S ON L.citizenshipno = S.citizenshipno WHERE S.citizenshipno = @CitizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CitizenshipNo", citizenshipNo);

            return cmd.ExecuteScalar() as string;
        }
        public bool verify(string postPassword, string password)
        {
            if (postPassword == password)
            {
                return true;
            }

            return false;

        }
        // kimlik numarasına göre labpersonelini getiriyor
        public Personal getLabPersonal(string citizenshipno)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select * from LabPersonalDataView  where citizenshipno = @citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipno);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Personal personal = new Personal
                {
                    id = (long)reader["personal_no"],
                    department = reader["department"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    gender = reader["gender"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    age = (int)reader["age"]

                };

                return personal;
            }
            conn.Close();
            return null;
        }
        // Kimlik numarsaına göre admini getiriyor
        public Personal getAdmin(string citizenshipno)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select * from AdminDataView  where citizenshipno = @citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipno);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Personal personal = new Personal
                {
                    id = (long)reader["personal_no"],
                    department = reader["department"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    gender = reader["gender"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),
                    age = (int)reader["age"]

                };

                return personal;
            }
            conn.Close();
            return null;
        }
        // Kimlik numarasına göre Sekreteri getiriyor
        public Personal getSecretary(string citizenshipno)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // view kullandık 
            string query = "select * from SecretaryDataView where citizenshipno = @citizenshipNo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@citizenshipNo", citizenshipno);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Personal secretary = new Personal
                {
                    id = (long)reader["personal_no"],
                    department = reader["department"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    firstName = reader["name"].ToString(),
                    lastName = reader["lastname"].ToString(),
                    gender = reader["gender"].ToString(),
                    dateOfBirth = reader["dateofbirth"].ToString(),
                    contactNumber = reader["contactnumber"].ToString(),
                    citizenshipNo = reader["citizenshipno"].ToString(),

                };

                return secretary;
            }
            conn.Close();
            return null;

        }
        // secretaryıd ve tarihine göre muayeneleri getiriyor 
        public IEnumerable<Appointments> getAppointmentsBySecretaryId(long id, string date)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            DateTime dateParse = DateTime.Parse(date);
            string query = "select * from dbo.GetAppointmentsBySecretaryId(@ID,@Date) order by [time]";
            SqlCommand command = new SqlCommand(query, conn);
            command.Parameters.AddWithValue("@ID", id);
            command.Parameters.AddWithValue("@Date", dateParse);
            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                appointments_list.Add(new Appointments
                {
                    appointment_no = (long)reader["appointment_no"],
                    patient_no = (long)reader["patient_no"],
                    patient_name = reader["patient_name"].ToString(),
                    patient_lastname = reader["patient_lastname"].ToString(),
                    date = reader["date"].ToString(),
                    time = reader["time"].ToString(),
                    department_name = reader["department_name"].ToString(),
                    doctor_no = (long)reader["doctor_no"],
                    doctor_name = reader["doctor_name"].ToString(),
                    doctor_lastname = reader["doctor_lastname"].ToString(),
                });
            };
            conn.Close();
            return appointments_list;
        }
        // department ismine göre doktorları getiriyor
        public IEnumerable<DoctorSummary> getDoctorsSummary(string department_name)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "Select doctor_no,name,lastname from DoctorData Doc Join Department Dep on Doc.department_id = Dep.department_id where Dep.department_name = @DepartmentName";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@DepartmentName", department_name);
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                doctorsummary_list.Add(new DoctorSummary
                {
                    doctor_id = (long)reader["doctor_no"],
                    doctor_name = reader["name"].ToString(),
                    doctor_lastname = reader["lastname"].ToString(),

                });


            }
            conn.Close();
            return doctorsummary_list;
        }
        // muayeneyi başlatıyor
        public IEnumerable<ExaminationStatus> startExamination(long appointment_no, long secretary_id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            // Burada sp çalıştıryıro ve gelen değeleri listeye atayıp geri döndürüyor


            string query = "Exec DeleteAppointmentandCreateExamination @appointment_no =@Appointment_no,@secretary_id =@Secretary_id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Appointment_no", appointment_no);
            cmd.Parameters.AddWithValue("@Secretary_id", secretary_id);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                exam_list.Add(new ExaminationStatus 
                { 
                    examination_id = (long)reader["examination_id"],
                    appointment_no = (long)reader["appointment_no"],
                    patient_name = reader["name"].ToString(),
                    patient_lastname = reader["lastname"].ToString(),
                    date = reader["date"].ToString(),
                    time = reader["time"].ToString(),
                    doctor_name = reader["Doctorname"].ToString(),
                    doctor_lastname = reader["Doctorlastname"].ToString(),
                    status = (int)reader["status"]
                });
                
            }
            conn.Close();
            return exam_list;

        }
        // muayeneyi statusu 1 den  0 yaparak bitiriyor 
        public void updateExamination(long exam_id)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "UPDATE Examinations SET status = 0 WHERE examination_id = @Exam_id;";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Exam_id", exam_id);
            cmd.ExecuteNonQuery();
        }
        //Mevcut olan Bütün kan testlerini getiriyor
        public IEnumerable<BloodTest> getAllBloodTest()
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "select * from LabTests where [status] =1";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                bloodtest_list.Add(new BloodTest
                {
                    test_id = (long)reader["test_id"],
                    test_type = (long)reader["LabTestType_id"],
                    test_details = reader["test_details"].ToString()

                });
            }
            conn.Close();

            return bloodtest_list;
        }
        // Bir sp ile Kan testini Kaydediyor
        public void saveBloodTest(long id, string test)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            string query = "exec AddLabResultsAndSaveBloodTestResult @LabTestType_id= 1 , @labtest_no = @Id ,@values =@Test";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Test", test);
            cmd.ExecuteNonQuery();


        }
        //
        public void updatePersonalInfo(long admin_id, Personal personal)
        {
            SqlConnection conn = new SqlConnection(connectUrl);
            conn.Open();
            Personal personalInfo = null;
            string hold = null;
            // Kimlik numarasına ve Hangi tabloda olduğuna göre Personeli bilgilerini alıyor
            if (CheckPersonalExist(conn, personal.citizenshipNo, "SecretaryData"))
            {
                personalInfo = getSecretary(personal.citizenshipNo);
                hold = "SecretaryData";

            }
            else if (CheckPersonalExist(conn, personal.citizenshipNo, "LabPersonalData"))
            {
                personalInfo = getLabPersonal(personal.citizenshipNo);
                hold = "LabPersonalData";
            }
            else if (CheckPersonalExist(conn, personal.citizenshipNo, "AdminData"))
            {
                personalInfo = getAdmin(personal.citizenshipNo);
                hold = "AdminData";
            }
            // Eğer bir personel dönerse update işlemini başlatıyor 
            if (personalInfo != null)
            {

                string updateQuery = $"UPDATE [dbo].{hold} SET ";

                List<string> updateFields = new List<string>();
                // Database deki veriler ile değişen verileri karşılaştırıp sorgularının devamını listeye ekliyor  
                if (personalInfo.firstName != personal.firstName)
                    updateFields.Add($"name = '{personal.firstName}'");
                if (personalInfo.lastName != personal.lastName)
                    updateFields.Add($"lastname = '{personal.lastName}'");
                if (personalInfo.dateOfBirth != personal.dateOfBirth)
                    updateFields.Add($"dateofbirth = '{personal.dateOfBirth}'");
                if (personalInfo.gender != personal.gender)
                    updateFields.Add($"gender = '{personal.gender}'");
                if (personalInfo.contactNumber != personal.contactNumber)
                    updateFields.Add($"contactnumber = '{personal.contactNumber}'");
                // eğer bir fark varsa querye listedeki elemanları join ile ekliyor
                if (updateFields.Count > 0)
                {
                    updateQuery += string.Join(", ", updateFields);
                    updateQuery += " WHERE citizenshipNo = @citizenshipNo";

                    // Güncelleme işlemini yapıyor 
                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@citizenshipNo", personal.citizenshipNo);
                    // Burda yapılan güncelleme işlemini AdminActions tablosuna Update olarak ekliyor 
                    cmd.ExecuteNonQuery();
                    string insertActionQuery = "insert into AdminActions (admin_no,action_type,target_table,target_id,action_date) values (@admin_no,@action_type,@target_table,@target_id,GETDATE())";
                    SqlCommand logCmd = new SqlCommand(insertActionQuery, conn);
                    logCmd.Parameters.AddWithValue("@admin_no", admin_id);
                    logCmd.Parameters.AddWithValue("@action_type", "Update");
                    logCmd.Parameters.AddWithValue("@target_table", hold);
                    logCmd.Parameters.AddWithValue("@target_id", personal.id);
                    logCmd.ExecuteNonQuery();

                }
                conn.Close();

            }

        }
        // Gelen parametreye göre personel ekleme
        public void addPersonal(PersonalRegistration registration)
        {
            using (SqlConnection conn = new SqlConnection(connectUrl))
            {
                conn.Open();

                string query = "";
                string regQuery = "";
                string logQuery = "";
                DateTime dateTime = DateTime.Parse(registration.personal.dateOfBirth);
                // Burada Personel türüne göre queryleri  oluşturuyor 
                if (registration.personalT == "Secretary")
                {
                    query = @"INSERT INTO SecretaryData 
                        (name, lastname, gender, dateofbirth, contactnumber, citizenshipno, department_id)
                      VALUES 
                        (@FirstName, @LastName, @Gender, @DateOfBirth, @ContactNumber, @CitizenshipNo, 
                         (SELECT department_id FROM Department WHERE department_name = @Department_name))";

                    regQuery = @"INSERT INTO SecretaryLogin 
                           (secretary_no, citizenshipno, password)
                         VALUES 
                           ((SELECT secretary_no FROM SecretaryData WHERE citizenshipno = @Citizenshipno), 
                            @Citizenshipno, @Password)";

                    logQuery = "SELECT secretary_no FROM SecretaryData WHERE citizenshipno = @CitizenshipNo";
                }
                else if (registration.personalT == "LabPersonal")
                {
                    query = @"INSERT INTO LabPersonalData 
                        (name, lastname, gender, dateofbirth, contactnumber, citizenshipno, LabTestType_id)
                      VALUES 
                        (@FirstName, @LastName, @Gender, @DateOfBirth, @ContactNumber, @CitizenshipNo, 
                         (SELECT LabTestType_id FROM LabTestType WHERE labTestType_name = @Department_name))";

                    regQuery = @"INSERT INTO LabPersonalLogin 
                           (labPersonal_no, citizenshipno, password)
                         VALUES 
                           ((SELECT labPersonal_no FROM LabPersonalData WHERE citizenshipno = @Citizenshipno), 
                            @Citizenshipno, @Password)";

                    logQuery = "SELECT labPersonal_no FROM LabPersonalData WHERE citizenshipno = @CitizenshipNo";
                }
                else if (registration.personalT == "Admin")
                {
                    query = @"INSERT INTO AdminData 
                        (name, lastname, gender, dateofbirth, contactnumber, citizenshipno, department_id)
                      VALUES 
                        (@FirstName, @LastName, @Gender, @DateOfBirth, @ContactNumber, @CitizenshipNo, 
                         (SELECT department_id FROM AdminDepartment WHERE department_name = @Department_name))";

                    regQuery = @"INSERT INTO AdminLogin 
                           (admin_no, citizenshipno, password)
                         VALUES 
                           ((SELECT admin_no FROM AdminData WHERE citizenshipno = @Citizenshipno), 
                            @Citizenshipno, @Password)";

                    logQuery = "SELECT admin_no FROM AdminData WHERE citizenshipno = @CitizenshipNo";
                }
                // Eğer Queryler boş değilse  sırayla bu queryleri çalıştırıyor
                if (!string.IsNullOrEmpty(query) && !string.IsNullOrEmpty(regQuery) && !string.IsNullOrEmpty(logQuery))
                {
                    using (SqlCommand personalCmd = new SqlCommand(query, conn))
                    {
                        personalCmd.Parameters.AddWithValue("@FirstName", registration.personal.firstName);
                        personalCmd.Parameters.AddWithValue("@LastName", registration.personal.lastName);
                        personalCmd.Parameters.AddWithValue("@Gender", registration.personal.gender);
                        personalCmd.Parameters.AddWithValue("@DateOfBirth", dateTime);
                        personalCmd.Parameters.AddWithValue("@ContactNumber", registration.personal.contactNumber);
                        personalCmd.Parameters.AddWithValue("@CitizenshipNo", registration.personal.citizenshipNo);
                        personalCmd.Parameters.AddWithValue("@Department_name", registration.personal.department_name);
                        personalCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand regCmd = new SqlCommand(regQuery, conn))
                    {
                        regCmd.Parameters.AddWithValue("@Citizenshipno", registration.loginRequestReg.CitizenshipNo);
                        regCmd.Parameters.AddWithValue("@Password", registration.loginRequestReg.Password);
                        regCmd.ExecuteNonQuery();
                    }

                    string insertActionQuery = $@"
                        INSERT INTO AdminActions 
                        (admin_no, action_type, target_table, target_id, action_date)
                        VALUES 
                        (@AdminNo, @ActionType, @TargetTable, ({logQuery}), GETDATE())";

                    using (SqlCommand logCmd = new SqlCommand(insertActionQuery, conn))
                    {
                        logCmd.Parameters.AddWithValue("@AdminNo", registration.adminId);
                        logCmd.Parameters.AddWithValue("@ActionType", "Insert");
                        logCmd.Parameters.AddWithValue("@TargetTable", $"{registration.personalT}Data");
                        logCmd.Parameters.AddWithValue("@CitizenshipNo", registration.personal.citizenshipNo);
                        logCmd.ExecuteNonQuery();
                    }
                }
            }
        }
        // 
        public HospitalManagementData  GetHospitalManagementData()
        {

            using (var connection = new SqlConnection(connectUrl))
            {
                connection.Open();
                // Bu sp yi çağırıyor 
                string query = "exec GetHospitalManagementData";
                SqlCommand cmd = new SqlCommand(query, connection);
                // Dönen verileri HospitalManagementData nesnesini oluşturup içine atıyr
                // Burada birden fazla tablo olduğu için reader.NextResult() ile tüm tabloları okuyor
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
               
                    var hospitalData = new HospitalManagementData();

          
                    if (reader.Read())
                    {
                        hospitalData.Patients = new PatientInfo
                        {
                            TotalPatients = (int)reader["TotalPatients"],
                            AverageAge = (int)reader["AverageAge"],
                            MalePatients = (int)reader["MalePatients"],
                            FemalePatients = (int)reader["FemalePatients"]
                        };
                    }

                    if (reader.NextResult())
                    {
                        var doctors = new List<DoctorInfo>();
                        while (reader.Read())
                        {
                            doctors.Add(new DoctorInfo
                            {
                                DepartmentName = reader["department_name"].ToString(),
                                TotalDoctors = (int)reader["TotalDoctors"]
                            });
                        }
                        hospitalData.Doctors = doctors;
                    }

                  
                    if (reader.NextResult())
                    {
                        var staff = new List<StaffInfo>();
                        while (reader.Read())
                        {
                            staff.Add(new StaffInfo
                            {
                                Role = reader["Role"].ToString(),
                                TotalCount = (int)reader["TotalCount"]
                            });
                        }
                        hospitalData.Staff = staff;
                    }

                   
                    if (reader.NextResult())
                    {
                        var appointments = new List<AppointmentInfo>();
                        while (reader.Read())
                        {
                            appointments.Add(new AppointmentInfo
                            {
                                AppointmentDate = reader["AppointmentDate"].ToString(),
                                TotalAppointments = (int)reader["TotalAppointments"]
                            });
                        }
                        hospitalData.Appointments = appointments;
                    }
                    return hospitalData;


                }

               




            }

            return null;

        }































    }
}
