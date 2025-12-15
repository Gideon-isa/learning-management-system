using Lms.CourseManagement.Application.Abstractions;
using Lms.CourseManagement.Application.Features.Module.Dto;
using Lms.CourseManagement.Domain.Exceptions;
using Lms.CourseManagement.Domain.Repositories;
using Lms.Shared.Abstractions.Interfaces.Request;
using Lms.SharedKernel.Common.Wrappers;
using Lms.SharedKernel.Domain;
using Mapster;

namespace Lms.CourseManagement.Application.Features.Module.Commands
{
    public class UpdateCourseModuleCommandHandler : ICustomRequestHandler<UpdateCourseModuleCommand, IResponseWrapper<CourseModuleResponse>>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly ICourseManagementUnitOfWork _courseManagementUnitOfWork;

        public UpdateCourseModuleCommandHandler(ICourseRepository courseRepository, ICourseManagementUnitOfWork courseManagementUnitOfWork)
        {
            _courseRepository = courseRepository;
            _courseManagementUnitOfWork = courseManagementUnitOfWork;
        }

        public async Task<IResponseWrapper<CourseModuleResponse>> Handle(UpdateCourseModuleCommand request, CancellationToken cancellationToken)
        {
            var course = await _courseRepository.GetByIdAsync(request.CourseId, cancellationToken) ??
                throw DomainException.Create<CourseModuleNotFoundException>("Course Module not found");

            var updatedCourseModule = course.UpdateCourseModule(request.ModuleId, request.Title, request.Description);
            await _courseManagementUnitOfWork.SaveChangesAsync(cancellationToken);
            var courseModuleDto = updatedCourseModule.Adapt<CourseModuleResponse>();
            return await ResponseWrapper<CourseModuleResponse>.SuccessAsync(data: courseModuleDto, ["Course Module updated successfully"]);
        }
    }
}
