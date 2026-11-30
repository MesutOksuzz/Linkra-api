using AutoMapper;
using Linkra.Domain.Entities;

namespace Linkra.Application.Features.Auth;

public class AuthMappingProfile : Profile 
{
    public AuthMappingProfile()
    {
        CreateMap<RegisterRequest, User>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

        CreateMap<User, UserResponse>();
    }
}