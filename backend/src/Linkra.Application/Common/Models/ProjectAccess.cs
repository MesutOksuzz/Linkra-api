using Linkra.Domain.Projects;
using Linkra.Domain.Workspaces;

namespace Linkra.Application.Common.Models;

public record ProjectAccess(Project Project, WorkspaceMember Membership);

//ApiResponse'un yanında, çünkü birden fazla özellik (Projects, ileride WorkItems) kullanacak.