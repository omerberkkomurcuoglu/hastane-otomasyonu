using ServerApp.Models;
namespace ServerApp.Repository
{
    public interface IPatientsRepository
    {
        IEnumerable<Patient> GetAllPatients();
        bool verify(string postPassword, string password);
        Patient verifyPatient(string citizenshipNo, string password);
        Patient getPatient(string citizenshipNo);
        void addPatient(PatientRegistration registration);

        void addPrescription(Medicines[] medicines);

        IEnumerable<Medicines> getMedicines(long citizenshipNo);

        IEnumerable<BloodTestResult> getBloodTestResultById(long id);

        IEnumerable<AppointmentReq>  getAppointmentsByPatientId(long id);

        void deleteAppointmentById(long id);
        IEnumerable<Diseases> getDiseasesById(long id);

        void updatePatientInfo(long admin_id ,Patient patient);
    }

}
