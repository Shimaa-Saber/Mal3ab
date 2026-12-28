using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediatR;

namespace Mal3ab.Application.Features.Bookings.StartPayment;

public record StartPaymentCommand(Guid BookingId) : IRequest<StartPaymentResponse>;
