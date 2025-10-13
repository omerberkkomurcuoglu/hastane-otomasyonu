using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerApp.Models;
using ServerApp.Repository;
using ServerApp.Service;

namespace ServerApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private IPatientsService patientsService;
        public PatientsController(IPatientsService patientsservice)
        {
            this.patientsService = patientsservice;
        }
        [HttpGet]
        public IActionResult GetAllPatients()
        {
           var patients= patientsService.GetAllPatients();
            return Ok(patients);
        }
        

        [HttpPost]
        public IActionResult verifyPatient([FromBody] LoginRequest loginRequest)
        {
            if (string.IsNullOrEmpty(loginRequest.CitizenshipNo) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest("Kullanıcı verileri boş olamaz.");
            }

            Patient patient = patientsService.verifyPatient(loginRequest.CitizenshipNo, loginRequest.Password);

            if (patient == null)
            {
               
                return Unauthorized("Geçersiz kimlik numarası veya şifre.");
            }

            return Ok(patient);
        }
        [HttpPost("add")]

        public async Task<IActionResult> addPatient([FromBody] PatientRegistration registration)
        {
            if (registration == null)
                return BadRequest("Registration data is missing.");
            if (registration.patient == null)
                return BadRequest("Patient data is missing.");
            if (registration.loginRequestReg == null)
                return BadRequest("Login request data is missing.");


            patientsService.addPatient(registration);

           return Ok(new { message = "Success" });
        }
        [HttpPost("Prescription")]

        public IActionResult addPrescription([FromBody]  Medicines[] medicines)
        {

            this.patientsService.addPrescription(medicines);
            return Ok(new { message = "Success" });
        }
        [HttpPost("getMedicines")]
        public IActionResult getMedicines([FromBody] long citizenshipNO)
        {
            var medicines = this.patientsService.getMedicines(citizenshipNO);
            return Ok(medicines);
        }
        [HttpPost("getLabResult")]
        public IActionResult getBloodTestResultById([FromBody] long id )
        {
            var results = this.patientsService.getBloodTestResultById(id);
            return Ok(results);
        }
        [HttpPost("getAppointments")]
        public IActionResult getAppointmentsByPatientId([FromBody]  long id)
        {
            var results = this.patientsService.getAppointmentsByPatientId(id);
            return Ok(results);
        }
        [HttpPost("deleteAppointment")]
        public IActionResult deleteAppointmentById([FromBody] long id)
        {
            this.patientsService.deleteAppointmentById(id);
            return Ok(new { message = "Success" });
        }
        [HttpPost("getDiseases")]
        public IActionResult getDiseasesById([FromBody] long id)
        {
            var results = this.patientsService.getDiseasesById(id);
            return Ok(results);
        }

        [HttpPut("{id}")]
        public IActionResult updatePatientInfo(long id, [FromQuery] long admin_id, [FromBody] Patient updatedPatient)
        {
            this.patientsService.updatePatientInfo(admin_id, updatedPatient);
            return Ok(new { message = "Success" });
        }



    }
}
