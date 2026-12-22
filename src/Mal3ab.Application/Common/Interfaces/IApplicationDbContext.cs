using Mal3ab.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Mal3ab.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Venue> Venues { get; }
    DbSet<Pitch> Pitches { get; }
    DbSet<Amenity> Amenities { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<Payment> Payments { get; }
    DbSet<PaymentWebhookEvent> PaymentWebhookEvents { get; }
    DbSet<OpenMatch> OpenMatches { get; }
    DbSet<Review> Reviews { get; }
    DbSet<Payout> Payouts { get; }
    DbSet<OutboxMessage> OutboxMessages { get; }
    DbSet<PricingRule> PricingRules { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
