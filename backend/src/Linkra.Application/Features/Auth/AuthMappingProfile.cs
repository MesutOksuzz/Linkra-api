using AutoMapper;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using Linkra.Application.Features.Auth.Models.Responses.Users;
using Linkra.Domain.Users;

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