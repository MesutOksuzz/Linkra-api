using AutoMapper;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Models;
using Linkra.Application.Features.Auth.Models;
using Linkra.Application.Features.Auth.Models.Requests.Users;
using Linkra.Application.Features.Auth.Models.Responses.Users;
using Linkra.Domain.Users;
using MediatR;


namespace Linkra.Application.Features.Auth.Register;

public record RegisterCommand(RegisterRequest Request) : IRequest<ApiResponse<UserResponse>>;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ApiResponse<UserResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IPasswordHasher passwordHasher;
    private readonly IMapper mapper;
    
    public RegisterCommandHandler(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.passwordHasher = passwordHasher;
        this.mapper = mapper;
    }
    public async Task<ApiResponse<UserResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.UserRepository.AnyAsync(x => x.Email == email))
            return new ApiResponse<UserResponse>("Bu e-posta adresi zaten kayıtlı.");

        var user = mapper.Map<User>(request.Request);
        user.Email = email;
        user.PasswordHash = passwordHasher.Hash(request.Request.Password);

        await unitOfWork.UserRepository.AddAsync(user);
        await unitOfWork.Complete(cancellationToken);

        var response = mapper.Map<UserResponse>(user);
        return new ApiResponse<UserResponse>(response);
    }
}
