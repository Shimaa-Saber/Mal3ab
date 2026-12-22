using Mal3ab.Domain.Entities;

namespace Mal3ab.Application.Common.Interfaces;

public interface ITokenService
{
    string CreateAccessToken(User user);
}
