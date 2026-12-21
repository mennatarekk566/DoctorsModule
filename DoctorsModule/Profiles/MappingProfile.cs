using AutoMapper;
using DoctorsModule.DTOs.Doctors;
using DoctorsModule.Entities;

namespace DoctorsModule.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        MapDoctor();
    }

    private void MapDoctor()
    {
        CreateMap<Doctor, DoctorDto>()
            .ForMember(dest => dest.ClinicName,
                       opt => opt.MapFrom(src => src.Clinic != null ? src.Clinic.Name : null));
        CreateMap<CreateDoctorDto, Doctor>();
        CreateMap<UpdateDoctorDto, Doctor>();
    }
}
