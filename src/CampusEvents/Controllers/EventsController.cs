using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CampusEvents.Controllers;

public class EventsController : Controller
{
	private const int DefaultPageSize = 10;
	private static readonly IReadOnlyList<int> AllowedPageSizes = Array.AsReadOnly(new[] { 10, 25, 50 });
	private readonly ILogger<EventsController> _logger;
	private readonly ApplicationDbContext _context;
	private readonly TimeProvider _timeProvider;

	public EventsController(ILogger<EventsController> logger, ApplicationDbContext context, TimeProvider timeProvider)
	{
		_logger = logger;
		_context = context;
		_timeProvider = timeProvider;
	}

	public async Task<IActionResult> Index(string? search, int? categoryId, int? page, int? pageSize)
	{
		_logger.LogInformation("Loading Published upcoming CEMS events with public filters and paging.");

		var currentPageSize = pageSize.GetValueOrDefault(DefaultPageSize);
		if (!AllowedPageSizes.Contains(currentPageSize) ||
			(Request.Query.ContainsKey(nameof(pageSize)) && !pageSize.HasValue))
		{
			Response.StatusCode = StatusCodes.Status400BadRequest;
			return View("BadRequest", new ErrorPageViewModel
			{
				Title = "Invalid Page Size",
				Message = "Choose a page size of 10, 25, or 50.",
				ReturnUrl = Url.Action(nameof(Index), "Events"),
				ReturnLabel = "Return to Events"
			});
		}

		var now = _timeProvider.GetLocalNow().DateTime;
		var query = _context.Events.AsNoTracking()
			.Include(eventItem => eventItem.Category)
			.Where(eventItem => eventItem.Status == EventStatus.Published && eventItem.StartDateTime > now);

		if (!string.IsNullOrWhiteSpace(search))
		{
			var searchTerm = search.Trim();
			query = query.Where(eventItem =>
				eventItem.Title.Contains(searchTerm) || eventItem.Location.Contains(searchTerm));
		}

		if (categoryId.HasValue)
		{
			query = query.Where(eventItem => eventItem.CategoryId == categoryId.Value);
		}

		var totalCount = await query.CountAsync();
		var totalPages = (int)Math.Ceiling(totalCount / (double)currentPageSize);
		var currentPage = Math.Clamp(page.GetValueOrDefault(1), 1, Math.Max(1, totalPages));

		var events = await query
			.OrderBy(eventItem => eventItem.StartDateTime)
			.ThenBy(eventItem => eventItem.Id)
			.Skip((currentPage - 1) * currentPageSize)
			.Take(currentPageSize)
			.ToListAsync();

		var categories = await _context.Categories.AsNoTracking()
			.OrderBy(category => category.Name)
			.ToListAsync();

		return View(new EventSearchViewModel
		{
			Events = events,
			Categories = categories,
			Search = search,
			CategoryId = categoryId,
			CurrentPage = currentPage,
			PageSize = currentPageSize,
			PageSizeOptions = AllowedPageSizes,
			TotalCount = totalCount,
			TotalPages = totalPages
		});
	}
    public async Task<IActionResult> Details(int id)
{
    var eventItem = await _context.Events.AsNoTracking()
        .Include(item => item.Category)
        .Include(item => item.Organizer)
        .SingleOrDefaultAsync(item =>
            item.Id == id && item.Status == EventStatus.Published);

    if (eventItem is null)
    {
        return EventNotFound();
    }

    return View(eventItem);
}

private ViewResult EventNotFound()
{
    Response.StatusCode = StatusCodes.Status404NotFound;
    return View("EventNotFound");
}

}
