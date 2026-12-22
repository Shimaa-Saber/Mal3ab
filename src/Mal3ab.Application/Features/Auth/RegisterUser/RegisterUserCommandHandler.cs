using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mal3ab.Application.Common.Exceptions;
using Mal3ab.Application.Common.Interfaces;
using Mal3ab.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Features.Auth.RegisterUser;
public class RegisterUserCommandHandler(
    IApplicationDbContext db,
    IPasswordHasher passwordHasher,
    TimeProvider timeProvider) : IRequestHandler<RegisterUserCommand, Guid>
{
    public async Task<Guid> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await db.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (emailExists)
            throw new ConflictException("This email is already registered.");

        var user = User.Create(
            request.FullName,
            email,
            request.Phone,
            passwordHasher.Hash(request.Password),
            request.Role,
            timeProvider.GetUtcNow().UtcDateTime);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
