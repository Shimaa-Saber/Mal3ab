using MediatR;

namespace Mal3ab.Application.Features.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;

public record LoginResponse(string AccessToken, Guid UserId, string FullName, string Role);
