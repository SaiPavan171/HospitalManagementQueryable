using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IServices;
using HospitalManagementQueryable.Models.DTOs;
using System.Numerics;

namespace HospitalManagementQueryable.Services
{
    public class DoctorService:IDoctorService
    {
        public readonly IDoctorManager _manager;
        public DoctorService(IDoctorManager manager)
        {
            _manager = manager;
        }
        public async Task<IEnumerable<DoctorResponse>> GetAllAsync()
        {
            return await _manager.GetAllAsync();
        }
        public async Task<DoctorResponse> GetByIdAsync(int id)
        {
           return await _manager.GetByIdAsync(id);
        }
        public async Task DeleteAsync(int id)
        {
            await _manager.DeleteAsync(id);
        }
        public async Task CreateAsync(DoctorCreate doctorCreate)
        {
           await _manager.CreateAsync(doctorCreate);
        }
        public async Task UpdateAsync(int id, DoctorUpdate doctorUpdate)
        {
            await _manager.UpdateAsync(id,  doctorUpdate);
        }
        public async Task<IEnumerable<DoctorResponse>> TopDoctorsAsync(string specialization, int limit)
        {
            return await _manager.TopDoctorsAsync(specialization,limit);

        }
        public async Task<IEnumerable<PatientDoctorResponse>> DoctorWithPatientAsync( )
        {

            return await _manager.DoctorWithPatientAsync();
        }
    }
}
