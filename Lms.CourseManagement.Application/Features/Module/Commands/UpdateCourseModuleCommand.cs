using Lms.CourseManagement.Application.Features.Module.Dto;
using Lms.Shared.Abstractions.Interfaces.Request;
using Lms.SharedKernel.Common.Wrappers;

namespace Lms.CourseManagement.Application.Features.Module.Commands
{
    public class UpdateCourseModuleCommand : ICustomRequest<IResponseWrapper<CourseModuleResponse>>
    {
        public Guid CourseId { get; set; }
        public Guid ModuleId { get; set; }
        public string Title { get;  set; }
        public string Description { get; set; }

        public UpdateCourseModuleCommand()
        {
            
        }

        public UpdateCourseModuleCommand(Guid courseId, Guid moduleId)
        {
            CourseId = courseId;
            ModuleId = moduleId;
        }
    }
}
