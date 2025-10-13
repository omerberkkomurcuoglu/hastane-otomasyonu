using ServerApp.Models;


namespace ServerApp.Repository
{
    public interface IPersonalRepository
    {
        bool verify(string postPassword, string password);
        Personal getSecretary(string citizenshipno);
        IEnumerable<Appointments> getAppointmentsBySecretaryId(long id, string date);
        IEnumerable<DoctorSummary> getDoctorsSummary(string department_name);
        IEnumerable<ExaminationStatus> startExamination (long appointment_no, long secretary_id);
        void updateExamination(long exam_id);
        Personal getLabPersonal(string citizenshipno);
        Personal getAdmin(string citizenshipno);
        Personal verifyPersonal(string citizenshipno, string password);

        IEnumerable<BloodTest> getAllBloodTest();

        void saveBloodTest(long id ,string test);

        IEnumerable<Personal> GetAllPersonal(string personalType);

        void updatePersonalInfo(long admin_id, Personal personal);

        void addPersonal(PersonalRegistration registration);
        HospitalManagementData GetHospitalManagementData();

        
    }
}
