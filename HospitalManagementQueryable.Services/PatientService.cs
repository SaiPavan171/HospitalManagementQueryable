using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.Services
{
    public class PatientService:IPatientService
    {
        protected readonly IPatientManager _manager;
        public PatientService(IPatientManager manager)
        {
            _manager = manager;
        }
        public async Task<IEnumerable<PatientResponse>> GetAllAsync()
        {
            return await _manager.GetAllAsync();
        }
        public async Task<PatientResponse> GetByIdAsync(int id)
        {
           return await _manager.GetByIdAsync(id);  
        }
        public async Task DeleteAsync(int id)
        {
           await _manager.DeleteAsync(id);
        }
        public async Task CreateAsync(PatientCreate patientCreate)
        {
            await _manager.CreateAsync(patientCreate);
          
        }
        public async Task UpdateAsync(int id, PatientUpdate patientUpdate)
        {
           await _manager.UpdateAsync(id, patientUpdate);
        }
        public async Task<IEnumerable<PatientResponse>> DoctorPatientAsync(string name)
        {
            return await _manager.DoctorPatientAsync(name);

        }
    }
}
