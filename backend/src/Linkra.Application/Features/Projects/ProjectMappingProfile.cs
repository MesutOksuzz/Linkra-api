using AutoMapper;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Projects.Models.Requests;
using Linkra.Application.Features.Projects.Models.Responses;
using Linkra.Domain.Projects;

namespace Linkra.Application.Features.Projects;

public class ProjectMappingProfile : Profile
{
    public ProjectMappingProfile()
    {
        CreateMap<CreateProjectRequest, Project>();
        CreateMap<Project, ProjectResponse>();
        
        CreateMap<ProjectAccess, ProjectDetailResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Project.Id))
            .ForMember(dest => dest.WorkspaceId, opt => opt.MapFrom(src => src.Project.WorkspaceId))
            .ForMember(dest => dest.WorkspaceName, opt => opt.MapFrom(src => src.Membership.Workspace.Name))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Project.Name))
            .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Project.Code))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Project.Description))
            .ForMember(dest => dest.MyRole, opt => opt.MapFrom(src => src.Membership.Role.ToString()))
            .ForMember(dest => dest.InsertedUser, opt => opt.MapFrom(src => src.Project.InsertedUser))
            .ForMember(dest => dest.InsertedDate, opt => opt.MapFrom(src => src.Project.InsertedDate))
            .ForMember(dest => dest.UpdatedDate, opt => opt.MapFrom(src => src.Project.UpdatedDate));
    }   
}