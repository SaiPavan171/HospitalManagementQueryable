using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.Services
{
    public class AppointmentService:IAppointmentService
    {
        protected readonly IAppointmentManager _manager;
        public AppointmentService(IAppointmentManager manager)
        {
            _manager = manager;
        }
        public async Task<IEnumerable<AppointmentResponse>> GetAllAsync()
        {
           return await _manager.GetAllAsync();
        }
        public async Task<AppointmentResponse> GetByIdAsync(int id)
        {
            return await _manager.GetByIdAsync(id);
        }
        public async Task DeleteAsync(int id)
        {
          await _manager.DeleteAsync(id);
        }
        public async Task CreateAsync(AppointmentCreate appointmentCreate)
        {
            await _manager.CreateAsync(appointmentCreate);
        }
        public async Task UpdateAsync(int id, AppointmentUpdate appointmentUpdate)
        {
         await _manager.UpdateAsync(id,  appointmentUpdate);   
        }
        public async Task<IEnumerable<AppointmentWithDoctorPatient>> AppointsWithDoctorAsync()
        {

            return await _manager.AppointsWithDoctorAsync();

        }
    }
}
