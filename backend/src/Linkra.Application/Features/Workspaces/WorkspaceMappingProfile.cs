using AutoMapper;
using Linkra.Application.Features.Workspaces.Models.Requests;
using Linkra.Application.Features.Workspaces.Models.Responses;
using Linkra.Domain.Workspaces;

namespace Linkra.Application.Features.Workspaces;

public class WorkspaceMappingProfile : Profile
{
    public WorkspaceMappingProfile()
    {
        CreateMap<CreateWorkspaceRequest, Workspace>();

        CreateMap<WorkspaceMember, WorkspaceResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Workspace.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Workspace.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Workspace.Description))
            .ForMember(dest => dest.InsertedDate, opt => opt.MapFrom(src => src.Workspace.InsertedDate))
            .ForMember(dest => dest.MyRole, opt => opt.MapFrom(src => src.Role.ToString()));
        
        
        CreateMap<WorkspaceMember, WorkspaceDetailResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Workspace.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Workspace.Name))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Workspace.Description))
            .ForMember(dest => dest.InsertedUser, opt => opt.MapFrom(src => src.Workspace.InsertedUser))
            .ForMember(dest => dest.InsertedDate, opt => opt.MapFrom(src => src.Workspace.InsertedDate))
            .ForMember(dest => dest.MyRole, opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.MemberCount, opt => opt.Ignore());

        CreateMap<WorkspaceMember, WorkspaceMemberResponse>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
            .ForMember(dest => dest.JoinedDate, opt => opt.MapFrom(src => src.InsertedDate));
    }
}