using AutoMapper;
using Domain;

namespace Application.Core;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // Maps Activity → Activity (for update)
        CreateMap<Activity, Activity>();
    }
}
