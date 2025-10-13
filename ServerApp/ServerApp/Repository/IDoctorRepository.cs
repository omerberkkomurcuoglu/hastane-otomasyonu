using ServerApp.Models;

namespace ServerApp.Repository
{
    public interface IDoctorRepository
    {
        IEnumerable<Department>GetAllDepartment();
        IEnumerable<DoctorSummary> GetDoctorById(long id);
        IEnumerable<AppointmentStatus> GetAppointmentHours(long id,string date);
        void createAppointment(AppointmentRequest appointment);
        Doctor verifyDoctor(string citizenshipno, string password);
        ExaminationInfo getExamInfo(long id);
        IEnumerable<BloodTests> GetBloodTests();
        void createBloodTest(RequestBloodTest requestBloodTest);
        IEnumerable<Doctor> GetAllDoctor();
        void saveReports(ReportRequest  report);

        void updateDoctorInfo(long admin_id,Doctor doctor);

        void addDoctor(DoctorRegistration registration,long admin_id);
        void deleteDoctor(DeleteDoctorRequest request);

    }
}
