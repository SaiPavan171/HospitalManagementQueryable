using AutoMapper;
using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IRepositries;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementQueryable.Managers
{
    public class AppointmentManager:IAppointmentManager
    {
        protected readonly IGenericRepository<Appointment> _repo;
        protected readonly IMapper _mapper;
        public AppointmentManager(IGenericRepository<Appointment> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<AppointmentResponse>> GetAllAsync()
        {
            var appointment = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<AppointmentResponse>>(appointment);
        }
        public async Task<AppointmentResponse> GetByIdAsync(int id)
        {
            var appointment = await _repo.GetByIdAsync(id);
            return _mapper.Map<AppointmentResponse>(appointment);
        }
        public async Task DeleteAsync(int id)
        {
            var appointment = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(appointment);
        }
        public async Task CreateAsync(AppointmentCreate appointmentCreate)
        {
            var appointment = _mapper.Map<Appointment>(appointmentCreate);
            await _repo.CreateAsync(appointment);
        }
        public async Task UpdateAsync(int id, AppointmentUpdate appointmentUpdate)
        {
            var appointment = await _repo.GetByIdAsync(id);
            if (appointment != null)
            {
                _mapper.Map(appointmentUpdate, appointment);
                await _repo.UpdateAsync(appointment);
            }
        }
        public async Task<IEnumerable<AppointmentWithDoctorPatient>> AppointsWithDoctorAsync()
        {
            var appointments = _repo.Query()
                .Include(a => a.Patient)
                .ThenInclude(a => a.Doctor);
            return _mapper.Map<IEnumerable<AppointmentWithDoctorPatient>>(appointments);

        }
    } 
}
