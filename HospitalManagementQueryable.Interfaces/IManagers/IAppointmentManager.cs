using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.Interfaces.IManagers
{
    public interface IAppointmentManager
    {
        Task<IEnumerable<AppointmentResponse>> GetAllAsync();
        Task<AppointmentResponse> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id,AppointmentUpdate appointment);
        Task CreateAsync(AppointmentCreate appointment);
        Task<IEnumerable<AppointmentWithDoctorPatient>> AppointsWithDoctorAsync();
    }
}
