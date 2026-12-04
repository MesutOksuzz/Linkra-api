using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Responses.Users;
using MediatR;

namespace Linkra.Application.Features.Auth.GetCurrentUser;

    public record GetCurrentUserQuery : IRequest<ApiResponse<UserResponse>>;

    public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, ApiResponse<UserResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ICurrentUserService currentUserService;
        private readonly IMapper mapper;    
    
        public GetCurrentUserQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.currentUserService = currentUserService;
            this.mapper = mapper;
        }
        public async Task<ApiResponse<UserResponse>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            if (currentUserService.UserId is not Guid userId)
                return new ApiResponse<UserResponse>("Kullanıcı bilgisi bulunamadı.");

            var user = await unitOfWork.UserRepository.GetByIdAsync(userId);
            if (user == null || !user.IsActive)
                return new ApiResponse<UserResponse>("Kullanıcı bulunamadı.");

            return new ApiResponse<UserResponse>(mapper.Map<UserResponse>(user));
        }
    }
