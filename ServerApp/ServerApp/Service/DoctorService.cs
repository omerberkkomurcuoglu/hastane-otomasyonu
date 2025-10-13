using ServerApp.Models;
using ServerApp.Repository;
using System.ComponentModel;

namespace ServerApp.Service
{
    public class DoctorService: IDoctorService
    {
        private IDoctorRepository doctorrepository;
        public DoctorService(IDoctorRepository doctorrepository)
        {
            this.doctorrepository = doctorrepository;
        }
        public IEnumerable<Department> GetAllDepartment() => doctorrepository.GetAllDepartment();

        public IEnumerable<DoctorSummary> GetDoctorById(long id)
        {
            return doctorrepository.GetDoctorById(id);
        }
        public IEnumerable<AppointmentStatus> GetAppointmentHours(long id, string date)
        {
            return doctorrepository.GetAppointmentHours(id, date);
        }
        public void createAppointment(AppointmentRequest appointment)
        {
           this.doctorrepository.createAppointment(appointment);
        }
        public Doctor verifyDoctor(string citizenshipno, string password)
        {
           return this.doctorrepository.verifyDoctor(citizenshipno, password);
        }
        public ExaminationInfo getExamInfo(long id)
        {
            return this.doctorrepository.getExamInfo(id);
        }
        public IEnumerable<BloodTests> GetBloodTests()
        {
            return  this.doctorrepository.GetBloodTests();
        }
        public void createBloodTest(RequestBloodTest requestBloodTest)
        {
            this.doctorrepository.createBloodTest(requestBloodTest);
        }
        public void saveReports(ReportRequest report)
        {
            this.doctorrepository.saveReports(report);
        }
        public IEnumerable<Doctor> GetAllDoctor()
        {
            return this.doctorrepository.GetAllDoctor();
        }

        public void updateDoctorInfo(long admin_id, Doctor doctor)
        {
            this.doctorrepository.updateDoctorInfo(admin_id,doctor);
        }
        public void addDoctor(DoctorRegistration registration,long admin_id)
        {
            this.doctorrepository.addDoctor(registration,admin_id);
        }
        public void deleteDoctor(DeleteDoctorRequest request)
        {
            this.doctorrepository.deleteDoctor(request);
        }

    }
}
