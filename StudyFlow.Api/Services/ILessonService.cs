using StudyFlow.Api.Dtos;

namespace StudyFlow.Api.Services;

public interface ILessonService
{
    Task<IReadOnlyList<LessonResponse>?> GetByCourseIdAsync(Guid courseId);
    Task<LessonResponse?> CreateAsync(Guid courseId, CreateLessonRequest request);
    Task<LessonResponse?> CompleteAsync(Guid courseId, Guid lessonId);
}
