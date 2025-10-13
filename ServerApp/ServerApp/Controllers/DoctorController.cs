using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.Models;
using ServerApp.Service;
using System.Diagnostics.Eventing.Reader;

namespace ServerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private IDoctorService doctorservice;
        public DoctorController(IDoctorService doctorservice)
        {
            this.doctorservice = doctorservice;
        }
        [HttpGet]
        public IActionResult GetAllPatients()
        {
            var doctors = doctorservice.GetAllDoctor();
            return Ok(doctors);
        }
        [HttpPost("add")]

        public IActionResult addDoctor([FromBody] DoctorRegistration registration, long admin_id)
        {
            if (registration == null)
                return BadRequest(new { message = "Kayıt verisi eksik." });

            if (registration.doctor == null)
                return BadRequest(new { message = "Doktor verisi eksik." });

            if (registration.loginRequestReg == null)
                return BadRequest(new { message = "Giriş isteği verisi eksik." });

            
            doctorservice.addDoctor(registration, admin_id);

            return Ok(new { message = "Success" });
        }


        [HttpPost]
        public IActionResult verifyDoctor([FromBody] LoginRequestD loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.CitizenshipNo) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Kullanıcı verileri boş olamaz.");
            }

            Doctor doctor = doctorservice.verifyDoctor(loginRequest.CitizenshipNo, loginRequest.Password);

            if (doctor == null)
            {

                return Unauthorized("Geçersiz kimlik numarası veya şifre.");
            }

            return Ok(doctor);
        }

    


        [HttpGet("Department")]
        public IActionResult GetAllDepartment()
        {
            var departments = doctorservice.GetAllDepartment();
            return Ok(departments);
        }
        [HttpPost("Department")]
        public IActionResult GetDoctorById([FromBody] long id)
        {
            if (id <= 0) // ID'nin geçerli bir sayı olup olmadığını kontrol edin
            {
                return BadRequest("Geçersiz ID.");
            }
            var doctors = doctorservice.GetDoctorById(id);

            return Ok(doctors);
        }
        [HttpPost("Hours")]
        public IActionResult GetAppointmentHours([FromBody] AppointmentHours request)
        {
            if (request == null)
            {
                return BadRequest("Request body is null.");
            }

            var hours = doctorservice.GetAppointmentHours(request.id,request.date);

            return Ok(hours);
        }
        [HttpPost("Appointment")]
        public IActionResult createAppointment([FromBody] AppointmentRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is null.");
            }

            doctorservice.createAppointment(request);
            return Ok(new { message = "Success" });
        }
        [HttpPost("GetExam")]
        public IActionResult getExamInfo([FromBody] long doctor_id)
        {
            if (doctor_id <= 0) 
            {
                return BadRequest("Geçersiz ID.");
            }
            var examinfo =doctorservice.getExamInfo(doctor_id);
            return Ok(examinfo);
        }
        [HttpGet("BloodTests")]
        public IActionResult GetBloodTests()
        {
            var bloodtest = doctorservice.GetBloodTests();
            return Ok(bloodtest);
        }
        [HttpPost("BloodTests")]

        public IActionResult createBloodTest([FromBody] RequestBloodTest requestBloodTest)
        {
            if (requestBloodTest == null)
            {
                return BadRequest("Request body is null.");
            }

            doctorservice.createBloodTest(requestBloodTest);
            return Ok(new { message = "Success" });
        }
        [HttpPost("Report")]
        public IActionResult saveReports([FromBody]  ReportRequest report)
        {
            if (report == null)
            {
                return BadRequest("Request body is null.");

            }
            doctorservice.saveReports(report);
            return Ok(new { message = "Success" });
        }

        [HttpPut("{id}")]

        public IActionResult updateDoctorInfo(long id, [FromQuery] long admin_id, [FromBody] Doctor updatedDoctor)
        {
            this.doctorservice.updateDoctorInfo(admin_id,updatedDoctor);

            return Ok(new { message = "Success" });
        }
        [HttpPost("Delete")]
        public IActionResult deleteDoctor([FromBody] DeleteDoctorRequest request)
        {
            if (request == null || request.id == 0)
            {
                return BadRequest("Request body is null or invalid.");
            }

            doctorservice.deleteDoctor(request);
            return Ok(new { message = "Success" });
        }


    }
}
