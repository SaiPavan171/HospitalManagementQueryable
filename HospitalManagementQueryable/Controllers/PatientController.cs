using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementQueryable.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        protected readonly IPatientService _service;
        public PatientController(IPatientService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var patients = await _service.GetAllAsync();
            if (patients == null || !patients.Any())
            {
                return NoContent();
            }
            return Ok(patients);
        }
        [HttpGet("single")]
        public async Task<IActionResult> GetByIdAsync([FromRoute]int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id Must be Greater Than Zero!");
            }
            var patient = await _service.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound($"Patient with {id} not found!");
            }
            return Ok(patient);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromQuery]int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id Must be Greater Than Zero!");
            }
            var patient = await _service.GetByIdAsync(id);
            if (patient == null)
            {
                return NotFound($"Patient with {id} not found to Delete!");
            }
            await _service.DeleteAsync(id);
            return Ok("Patient Deleted Successfully!");
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody]PatientCreate patient)
        {
            if(patient == null)
            {
                return BadRequest("You can not Add Null Values");
            }
            await _service.CreateAsync(patient);
            return Ok("Patient Successfully Created!");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromQuery]int id,[FromBody]PatientUpdate patientUpdate)
        {
            if (patientUpdate == null)
            {
                return BadRequest("You can not Update Null Values");
            }
            await _service.UpdateAsync(id,patientUpdate);
            return Ok("Patient Updated Successfully!");

        }
        [HttpGet("ByDoctorName")]
        public async Task<IActionResult> PatientByDoctorName([FromQuery]string name)
        {
            var patient = await _service.DoctorPatientAsync(name);
            return Ok(patient);
        }

    }
}
