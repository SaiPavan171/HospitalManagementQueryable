using AutoMapper;
using HospitalManagementQueryable.DataAccess.Entities;
using HospitalManagementQueryable.Models.DTOs;

namespace HospitalManagementQueryable.MappingProfile
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, AppointmentResponse>().ReverseMap();
            CreateMap<AppointmentCreate, Appointment>().ReverseMap();
            CreateMap<AppointmentUpdate, Appointment>().ReverseMap();

            CreateMap<Patient, PatientResponse>().ReverseMap();
            CreateMap<PatientCreate, Patient>().ReverseMap();
            CreateMap<PatientUpdate, Patient>().ReverseMap();


            CreateMap<Doctor, DoctorResponse>().ReverseMap();
            CreateMap<DoctorCreate, Doctor>()
                .ForMember(dest=>dest.Patients,opt=>opt.Ignore())
                .ForMember(dest=>dest.Appointments,opt=>opt.Ignore());
            CreateMap<DoctorUpdate, Doctor>().ReverseMap();

            CreateMap<Doctor, PatientDoctorResponse>().
                ForMember(dest => dest.Patients,
                opt => opt.MapFrom(src => src.Patients));

            CreateMap<Appointment,AppointmentWithDoctorPatient>()
                .ForMember(dest=>dest.DoctorName,opt=>
                opt.MapFrom(src=>src.Doctor!=null
                ?src.Doctor.Name
                :string.Empty))
                .ForMember(dest => dest.PatientName, opt =>
                opt.MapFrom(src=>src.Patient!=null
                ?$"{src.Patient.FirstName}  {src.Patient.LastName}"
                :string.Empty));

         

        }
    }
}
