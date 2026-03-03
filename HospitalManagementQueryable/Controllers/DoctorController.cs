using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementQueryable.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class DoctorController : ControllerBase
    {
        protected readonly IDoctorService _service;
        public DoctorController(IDoctorService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var doctors = await _service.GetAllAsync();
            if (doctors == null || !doctors.Any())
            {
                return NoContent();
            }
            return Ok(doctors);
        }
        [HttpGet("single")]
        public async Task<IActionResult> GetByIdAsync([FromRoute]int id)
        {
            var doctor = await _service.GetByIdAsync(id);
            if (doctor == null)
            {
                return NotFound($"Doctor with {id} not found!");
            }
            return Ok(doctor);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id Must be Greater than Zero!");
            }
            await _service.DeleteAsync(id);
            return Ok("Deleted Doctor Successfully!");
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] DoctorCreate doctor)
        {
            if (doctor == null)
            {
                return BadRequest("You can not Add Null Values");
            }
            await _service.CreateAsync(doctor);
            return Ok("Doctor Successfully Created!");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] DoctorUpdate doctor)
        {
            if (doctor == null)
            {
                return BadRequest("You can not update Null Values");
            }
            await _service.UpdateAsync(id, doctor);
            return Ok("Doctor Updated Successfully!");

        }
        [HttpGet("Top")]
        public async Task<IActionResult> TopDoctorsAsync([FromQuery]string Specialization, [FromQuery]int limit)
        {
            var doctors = await _service.TopDoctorsAsync(Specialization, limit);
            return Ok(doctors);
        }
        [HttpGet("PatientDoctor")]
        public async Task<IActionResult> DoctorWithPatientAsync()
        {
            var doctor = await _service.DoctorWithPatientAsync();
            return Ok(doctor);
        }


    }
}
