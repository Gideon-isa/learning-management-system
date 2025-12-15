using Lms.CourseManagement.Application.Abstractions;
using Lms.CourseManagement.Domain.Events;
using Lms.Shared.Application.CustomMediator.Interfaces.Notification;
using Lms.Shared.Application.EventDispatcher;
using Lms.Shared.IntegrationEvents.courseManagement;

namespace Lms.CourseManagement.Application.EventHandlers
{
    public class EditCourseModuleDomainEventHandler : ICustomNotificationHandler<DomainEventNotification <CourseModuleEditEvent>>
    {
        private readonly ICourseIntegrationEventPublisher _publisher;

        public EditCourseModuleDomainEventHandler(ICourseIntegrationEventPublisher publisher)
        {
            _publisher = publisher;
        }

        public async Task Handle(DomainEventNotification<CourseModuleEditEvent> notification, CancellationToken cancellationToken)
        {
            var courseModuleEvent =  notification.DomainEvent;
            var integrationEvent = new EditCourseModuleIntegrationEvent(
                courseModuleEvent.CourseId, 
                courseModuleEvent.ModuleId, 
                courseModuleEvent.Title, 
                courseModuleEvent.Description);

            await _publisher.PublishAsync(integrationEvent, cancellationToken);
        }
    }
}
