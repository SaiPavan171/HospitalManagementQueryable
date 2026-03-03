using AutoMapper;
using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IRepositries;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementQueryable.Managers
{
    public class PatientManager:IPatientManager
    {
        protected readonly IGenericRepository<Patient> _repo;
        protected readonly IMapper _mapper;
        public PatientManager(IGenericRepository<Patient> repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }   
        public async Task<IEnumerable<PatientResponse>> GetAllAsync()
        {
            var patients = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<PatientResponse>>(patients);
        }
        public async Task<PatientResponse> GetByIdAsync(int id)
        {
            var patient = await _repo.GetByIdAsync(id); 
            return _mapper.Map<PatientResponse>(patient);
        }
        public async Task DeleteAsync(int id)
        {
            var patient =await  _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(patient);
        }
        public async Task CreateAsync(PatientCreate patientCreate)
        {
            var patient = _mapper.Map<Patient>(patientCreate);
            await _repo.CreateAsync(patient);
        }
        public async Task UpdateAsync(int id, PatientUpdate patientUpdate)
        {
            var patient = await _repo.GetByIdAsync(id);
            if (patient != null)
            {
                _mapper.Map(patientUpdate,patient);
                await _repo.UpdateAsync(patient);
            }
        }
        public async Task<IEnumerable<PatientResponse>> DoctorPatientAsync(string name)
        {
            var patient =  _repo.Query()
                .Include(a => a.Doctor)
                .Where(a => a.Doctor.Name == name);
            return _mapper.Map<IEnumerable<PatientResponse>>(patient);    
        }
    }
}
