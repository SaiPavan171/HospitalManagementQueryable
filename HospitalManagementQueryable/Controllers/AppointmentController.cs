using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementQueryable.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AppointmentController : ControllerBase
    {
        protected readonly IAppointmentService _service;
        public AppointmentController(IAppointmentService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var appointments = await _service.GetAllAsync();
            if (appointments == null || !appointments.Any())
            {
                return NoContent();
            }
            return Ok(appointments);
        }
        [HttpGet("single/{id}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
        {
            var appointment = await _service.GetByIdAsync(id);
            if (appointment == null)
            {
                return NotFound($"Appointment with {id} not found!");
            }
            return Ok(appointment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest("Id Must be Greater than Zero!");
            }
            await _service.DeleteAsync(id);
            return Ok("Appointment Doctor Successfully!");
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] AppointmentCreate appointment)
        {
            if (appointment == null)
            {
                return BadRequest("You can not Add Null Values");
            }
            await _service.CreateAsync(appointment);
            return Ok("Doctor Successfully Created!");
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] AppointmentUpdate appointment)
        {
            if (appointment == null)
            {
                return BadRequest("You can not update Null Values");
            }
            await _service.UpdateAsync(id, appointment);
            return Ok("Doctor Updated Successfully!");

        }
        [HttpGet("Appointment/DoctorName")]
        public async Task<IActionResult> AppointsWithDoctorAsync()
        {
            var appointment = await _service.AppointsWithDoctorAsync();
            return Ok(appointment);
        }

    }
}
