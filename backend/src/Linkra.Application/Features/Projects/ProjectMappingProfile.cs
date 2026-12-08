using AutoMapper;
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
    }   
}