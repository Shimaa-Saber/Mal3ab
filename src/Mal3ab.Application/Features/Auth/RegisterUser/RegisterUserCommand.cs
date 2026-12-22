using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mal3ab.Domain.Enums;
using MediatR;

namespace Mal3ab.Application.Features.Auth.RegisterUser;
public record RegisterUserCommand(
    string FullName,
    string Email,
    string Phone,
    string Password,
    UserRole Role) : IRequest<Guid>;
