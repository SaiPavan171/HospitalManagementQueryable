using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.Interfaces.IManagers
{
    public interface IPatientManager
    {
        Task<IEnumerable<PatientResponse>> GetAllAsync();
        Task<PatientResponse> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(int id, PatientUpdate patient);
        Task CreateAsync(PatientCreate patient);
        Task<IEnumerable<PatientResponse>> DoctorPatientAsync(string name);
    }
}
