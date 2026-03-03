using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.Interfaces.IServices
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorResponse>> GetAllAsync();
        Task<DoctorResponse> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, DoctorUpdate doctor);
        Task CreateAsync(DoctorCreate doctor);
        Task<IEnumerable<DoctorResponse>> TopDoctorsAsync(string specialization, int limit);
        Task<IEnumerable<PatientDoctorResponse>> DoctorWithPatientAsync();
    }
}
