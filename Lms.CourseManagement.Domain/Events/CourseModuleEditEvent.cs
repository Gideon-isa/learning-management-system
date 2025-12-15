using Lms.SharedKernel.Domain;

namespace Lms.CourseManagement.Domain.Events
{
    public sealed record CourseModuleEditEvent(
        Guid CourseId, 
        Guid ModuleId, 
        string Title, 
        string Description) : DomainEvent { }

}
