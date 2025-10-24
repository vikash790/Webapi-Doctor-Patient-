using AutoMapper;
using Webapi1.Dto;
using Webapi1.Models;

namespace Webapi1.Mapping
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        { 
            CreateMap<Doctor,DoctorDto>().ReverseMap();
            CreateMap<Patient,PatientDto>().ReverseMap();
            CreateMap<Patient, PatientDetailDto>().ReverseMap();
            CreateMap<Patient, PatientUpdateDto>().ReverseMap();
        }

    }
}
