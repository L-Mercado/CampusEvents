using System.Security.Claims;

namespace CampusEvents.Security;

internal static class SecurityEvents
{
    public static void Record(
        ILogger logger,
        TimeProvider clock,
        HttpContext context,
        string action,
        string targetType,
        string targetId,
        string outcome)
    {
        logger.LogInformation(
            "Security event {OccurredAtUtc}: {Action} by {ActorId} on {TargetType}/{TargetId}: {Outcome}; trace {TraceId}",
            clock.GetUtcNow(), action, context.User.FindFirstValue(ClaimTypes.NameIdentifier),
            targetType, targetId, outcome, context.TraceIdentifier);
    }
}
