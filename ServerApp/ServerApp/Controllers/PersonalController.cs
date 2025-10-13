using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ServerApp.Models;
using ServerApp.Service;

namespace ServerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonalController : ControllerBase
    {
        private IPersonalService personalservice;
        public PersonalController(IPersonalService personalservice)
        {
            this.personalservice = personalservice;
        }
        [HttpPost]
        public IActionResult verifyPersonal([FromBody] LoginRequestP loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.CitizenshipNo) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Kullanıcı verileri boş olamaz.");
            }

            Personal personal = personalservice.verifyPersonal(loginRequest.CitizenshipNo, loginRequest.Password);

            if (personal == null)
            {

                return Unauthorized("Geçersiz kimlik numarası veya şifre.");
            }

            return Ok(personal);
        }
        [HttpPost("add")]
        public async Task<IActionResult> addPersonal([FromBody] PersonalRegistration registration)
        {
            if (registration == null)
                return BadRequest("Registration data is missing.");
            if (registration.personal == null)
                return BadRequest("Patient data is missing.");
            if (registration.loginRequestReg == null)
                return BadRequest("Login request data is missing.");
            if (registration.adminId <= 0)
                return BadRequest("Admin ID is missing or invalid.");
            var personalT = registration.personalT;

            personalservice.addPersonal(registration);

            return Ok(new { message = "Success" });
        }



        [HttpPost("Appointments")]
        public IActionResult getAppointmentsBySecretaryId([FromBody] AppointmentsRequestBySecretary request)
        {
            if (request == null)
            {
                return BadRequest("Request body is null.");
            }
            var appointments_list = personalservice.getAppointmentsBySecretaryId(request.secretary_id, request.date);
            return Ok(appointments_list);

        }

        [HttpPost("DoctorsAppointment")]
        public IActionResult getDoctorsSummary([FromBody] DepartmentRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is null.");
            }

            var doctorsummary_list = personalservice.getDoctorsSummary(request.DepartmentName);
            return Ok(doctorsummary_list);
        }
        [HttpPost("StartExam")]
        public IActionResult startExamination([FromBody] startExamRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body is null.");
            }
            var examinationStatus = personalservice.startExamination(request.appointment_no, request.secretary_id);
            return Ok(examinationStatus);
        }
        [HttpPost("EndExam")]

        public IActionResult endExamination([FromBody] long exam_id)
        {
            this.personalservice.updateExamination(exam_id);
            return Ok(new { message = "Success" });

        }

        [HttpGet("BloodTest")]

        public IActionResult getAllBloodTest()
        {
            var bloodtest_list = this.personalservice.getAllBloodTest();
            return Ok(bloodtest_list);
        }
        [HttpPost("BloodTest")]

        public IActionResult saveBloodTest([FromBody] BloodTestDto bloodTestDto)
        {
            this.personalservice.saveBloodTest(bloodTestDto.Id, bloodTestDto.Test);

            return Ok(new { message = "Success" });
        }


        [HttpPost("PersonalFetch")]
        public IActionResult GetAllPersonal([FromBody] PersonalRequest req)
        {
            var personal = personalservice.GetAllPersonal(req.personalType);
            return Ok(personal);
        }

        [HttpPut("{id}")]
        public IActionResult updatePersonalInfo(long id, [FromQuery] long admin_id, [FromBody] Personal updatedPersonal)
        {
            this.personalservice.updatePersonalInfo(admin_id, updatedPersonal);
            return Ok(new { message = "Success" });
        }
        [HttpGet("Data")]

        public IActionResult GetHospitalManagementData()
        {

            var data = this.personalservice.GetHospitalManagementData();
            return Ok(data);
        }
    }
}