using Linkra.Application.Common.Models;

namespace Linkra.Application.Common.Interfaces;

public interface IProjectAccessService
{
    Task<ProjectAccess?> GetAccessAsync(Guid projectId, Guid userId);
}