namespace Lms.Shared.IntegrationEvents.courseManagement
{
    public sealed record EditCourseModuleIntegrationEvent(Guid CourseId, Guid ModuleId, string Title, string Description)
    {
    }
}
