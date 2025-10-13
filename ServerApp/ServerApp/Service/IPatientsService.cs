using ServerApp.Models;

namespace ServerApp.Service
{
    public interface IPatientsService
    {
        IEnumerable<Patient> GetAllPatients();
        Patient verifyPatient(string citizenshipNo, string password);
        void addPatient(PatientRegistration registration);
        void addPrescription(Medicines[] medicines);
        IEnumerable<Medicines> getMedicines(long citizenshipNo);

        IEnumerable<BloodTestResult> getBloodTestResultById(long id);
        IEnumerable<AppointmentReq> getAppointmentsByPatientId(long id);

        void deleteAppointmentById(long id);

        IEnumerable<Diseases> getDiseasesById(long id);
        void updatePatientInfo(long admin_id,Patient patient);


    }
}
