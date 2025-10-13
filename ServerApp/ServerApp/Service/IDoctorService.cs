using ServerApp.Models;

namespace ServerApp.Service
{
    public interface IDoctorService
    {
        IEnumerable<Department> GetAllDepartment();
        IEnumerable<DoctorSummary> GetDoctorById(long id);

        IEnumerable<AppointmentStatus> GetAppointmentHours(long id, string date);
        Doctor verifyDoctor(string citizenshipno, string password);
        void createAppointment(AppointmentRequest appointment);
        ExaminationInfo getExamInfo(long id);
        IEnumerable<BloodTests> GetBloodTests();

        void createBloodTest(RequestBloodTest requestBloodTest);

        void saveReports(ReportRequest report);

        IEnumerable<Doctor> GetAllDoctor();

        void updateDoctorInfo(long admin_id, Doctor doctor);

        void addDoctor(DoctorRegistration registration,long admin_id);

        void deleteDoctor(DeleteDoctorRequest req);
    }
}
