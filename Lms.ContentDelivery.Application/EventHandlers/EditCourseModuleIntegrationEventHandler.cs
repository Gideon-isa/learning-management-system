using Lms.ContentDelivery.Application.Abstractions;
using Lms.ContentDelivery.Domain.Entities;
using Lms.ContentDelivery.Domain.Exceptions;
using Lms.ContentDelivery.Domain.Repositories;
using Lms.Shared.Abstractions.Messaging;
using Lms.Shared.Application.CustomMediator.Interfaces.Notification;
using Lms.Shared.IntegrationEvents.courseManagement;
using Lms.SharedKernel.Domain;

namespace Lms.ContentDelivery.Application.EventHandlers
{
    public class EditCourseModuleIntegrationEventHandler : ICustomNotificationHandler<IntegrationEventNotification<EditCourseModuleIntegrationEvent>>
    {
        private readonly ICourseContentRepository _courseContentRepository;
        private readonly IContentDeliveryUnitOfWork _unitOfWork;

        public EditCourseModuleIntegrationEventHandler(ICourseContentRepository courseContentRepository, IContentDeliveryUnitOfWork unitOfWork)
        {
            _courseContentRepository = courseContentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IntegrationEventNotification<EditCourseModuleIntegrationEvent> notification, CancellationToken cancellationToken)
        {
            var courseEvent = notification.IntegrationEvent;
            var courseContent = await _courseContentRepository.GetCourseContentByCourseIdAsync(courseEvent.CourseId, cancellationToken) 
                ?? throw DomainException.Create<CourseContentNotFoundException>("course content not found");

            var courseModule = courseContent.GetCoureseModuleById(courseEvent.ModuleId) 
                ?? throw DomainException.Create<CourseModuleNotFoundException>("course content not found");
            
            courseModule.UpdateModule(courseEvent.Title, courseEvent.Description);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
