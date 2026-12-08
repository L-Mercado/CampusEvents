using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Services;

public static class EventWriteLock
{
    public static Task<Event?> LoadAsync(ApplicationDbContext context, int eventId, bool tracking = true)
    {
        if (context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException("An active transaction is required to lock an Event.");
        }

        var query = context.Events.FromSqlInterpolated($@"
            SELECT * FROM [Events] WITH (UPDLOCK, HOLDLOCK)
            WHERE [Id] = {eventId}");

        return (tracking ? query.AsTracking() : query.AsNoTracking()).SingleOrDefaultAsync();
    }
}
