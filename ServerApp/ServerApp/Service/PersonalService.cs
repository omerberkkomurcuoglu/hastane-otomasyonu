using ServerApp.Models;
using ServerApp.Repository;

namespace ServerApp.Service
{
    public class PersonalService :IPersonalService
    {
        private IPersonalRepository personalrepository;
        public PersonalService(IPersonalRepository personalrepository)
        {
            this.personalrepository = personalrepository;
        }
        
        public IEnumerable<Appointments> getAppointmentsBySecretaryId(long id, string date)
        {
            return this.personalrepository.getAppointmentsBySecretaryId(id,date);
        }
        public IEnumerable<DoctorSummary> getDoctorsSummary(string department_name)
        {
            return this.personalrepository.getDoctorsSummary(department_name);
        }
        public IEnumerable<ExaminationStatus> startExamination(long appointment_no, long secretary_id)
        {

            return this.personalrepository.startExamination(appointment_no,secretary_id);
        }
        public void updateExamination(long exam_id)
        {
            this.personalrepository.updateExamination(exam_id);
        }
        public Personal verifyPersonal(string citizenshipno, string password)
        {
            return this.personalrepository.verifyPersonal(citizenshipno, password);
        }
        public IEnumerable<BloodTest> getAllBloodTest()
        {
            return this.personalrepository.getAllBloodTest();
        }
        public void saveBloodTest(long id, string test)
        {
            this.personalrepository.saveBloodTest(id,test);
        }
        public IEnumerable<Personal> GetAllPersonal(string personalType)
        {

            return this.personalrepository.GetAllPersonal(personalType);
        }
        public void updatePersonalInfo(long admin_id, Personal personal)
        {
            this.personalrepository.updatePersonalInfo(admin_id, personal);
        }
        public void addPersonal(PersonalRegistration registration)
        {
            this.personalrepository.addPersonal(registration);
        }
        public HospitalManagementData GetHospitalManagementData()
        {
            return this.personalrepository.GetHospitalManagementData();
        }

    }
}
