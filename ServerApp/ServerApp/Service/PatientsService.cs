using ServerApp.Models;
using ServerApp.Repository;

namespace ServerApp.Service
{
    public class PatientsService: IPatientsService
    {
        private IPatientsRepository patientsRepository;
        public PatientsService(IPatientsRepository patientsrepository)
        {
            this.patientsRepository = patientsrepository;
        }
        public IEnumerable<Patient> GetAllPatients() => patientsRepository.GetAllPatients();
        public Patient verifyPatient(string citizenshipNo, string password)
        {
            
            return this.patientsRepository.verifyPatient(citizenshipNo, password);
            
        }
        public void addPatient(PatientRegistration registration)
        {
             this.patientsRepository.addPatient(registration);
        }
        public void addPrescription(Medicines[] medicines)
        {
            this.patientsRepository.addPrescription(medicines);
        }

        public IEnumerable<Medicines> getMedicines(long citizenshipNo)
        {
            return this.patientsRepository.getMedicines(citizenshipNo);
        }
        public IEnumerable<BloodTestResult> getBloodTestResultById(long id)
        {
            return this.patientsRepository.getBloodTestResultById(id);
        }
        public IEnumerable<AppointmentReq> getAppointmentsByPatientId(long id)
        {
            return this.patientsRepository.getAppointmentsByPatientId((long) id);
        }
        public void deleteAppointmentById(long id)
        {
            this.patientsRepository.deleteAppointmentById(id);
        }
        public IEnumerable<Diseases> getDiseasesById(long id)
        {
            return this.patientsRepository.getDiseasesById(id);
        }
        public void updatePatientInfo(long admin_id,Patient patient)
        {
            this.patientsRepository.updatePatientInfo(admin_id,patient);
        }
    }
}
