using AutoMapper;
using Linkra.Application.Features.Auth.Models.Requests.Workspaces;
using Linkra.Application.Features.Auth.Models.Responses.Workspaces;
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
    }
}