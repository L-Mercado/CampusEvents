using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class DevelopmentSeedTests
{
    private const string SeedOrganizerId = "seed-organizer-001";
    private const string LibraryTitle = "Library Research Night";

    [Theory]
    [InlineData(null)]
    [InlineData("other-organizer")]
    [InlineData(SeedOrganizerId)]
    public async Task SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData(string? existingOrganizerId)
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
        const string existingLocation = "Existing location";

        if (existingOrganizerId is not null)
        {
            await using var setup = database.CreateContext();
            var start = clock.GetLocalNow().DateTime.AddDays(1);
            setup.Events.Add(new Event
            {
                Title = LibraryTitle,
                Description = "Existing event",
                Location = existingLocation,
                StartDateTime = start,
                EndDateTime = start.AddHours(1),
                Capacity = 10,
                Status = EventStatus.Published,
                CreatedAt = clock.GetLocalNow().DateTime,
                Category = new Category { Name = "Academic" },
                Organizer = new ApplicationUser { Id = existingOrganizerId, DisplayName = "Existing organizer" }
            });
            await setup.SaveChangesAsync();
        }

        for (var run = 0; run < 2; run++)
        {
            await using var context = database.CreateContext();
            await DbInitializer.SeedAsync(context, clock);

            Assert.Equal(new[] { "Academic", "Career", "Social" },
                await context.Categories.OrderBy(category => category.Name).Select(category => category.Name).ToArrayAsync());

            var events = await context.Events.AsNoTracking().ToListAsync();
            var sampleEvents = events.Where(item => item.OrganizerId == SeedOrganizerId).ToList();
            Assert.Equal(5, sampleEvents.Select(item => item.Title).Distinct().Count());
            Assert.Equal(5, sampleEvents.Count);
            Assert.Equal(existingOrganizerId == "other-organizer" ? 6 : 5, events.Count);

            if (existingOrganizerId is not null)
            {
                var existing = Assert.Single(events, item =>
                    item.OrganizerId == existingOrganizerId && item.Title == LibraryTitle);
                Assert.Equal(existingLocation, existing.Location);
            }
        }
    }
}
