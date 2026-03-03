using AutoMapper;
using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Interfaces.IManagers;
using HospitalManagementQueryable.Interfaces.IRepositries;
using HospitalManagementQueryable.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementQueryable.Managers
{
    public class DoctorManager:IDoctorManager
    {
        protected readonly IGenericRepository<Doctor> _repo;
        protected readonly IMapper _mapper;
        public DoctorManager(IGenericRepository<Doctor> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<DoctorResponse>> GetAllAsync()
        {
            var doctor = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<DoctorResponse>>(doctor);
        }
        public async Task<DoctorResponse> GetByIdAsync(int id)
        {
            var doctor = await _repo.GetByIdAsync(id);
            return _mapper.Map<DoctorResponse>(doctor);
        }
        public async Task DeleteAsync(int id)
        {
            var doctor = await _repo.GetByIdAsync(id);
            await _repo.DeleteAsync(doctor);
        }
        public async Task CreateAsync(DoctorCreate doctorCreate)
        {
            var doctor = _mapper.Map<Doctor>(doctorCreate);
            await _repo.CreateAsync(doctor);
        }
        public async Task UpdateAsync(int id, DoctorUpdate  doctorUpdate)
        {
            var doctor = await _repo.GetByIdAsync(id);
            if (doctor != null)
            {
                _mapper.Map(doctorUpdate, doctor);
                await _repo.UpdateAsync(doctor);
            }
        }
        public async Task<IEnumerable<DoctorResponse>> TopDoctorsAsync(string specialization,int limit)
        {
            var doctor = _repo.Query()
                .Where(a=>a.Specialization==specialization)
                .Take(limit)
                .ToList();
            return _mapper.Map<IEnumerable<DoctorResponse>>(doctor);

        }
        public async Task<IEnumerable<PatientDoctorResponse>> DoctorWithPatientAsync()
        {
            var doctor = await _repo.Query()
                .Include(a => a.Patients)
                .ToListAsync();
            return _mapper.Map<IEnumerable<PatientDoctorResponse>>(doctor);
        }
       
     
    }
}
