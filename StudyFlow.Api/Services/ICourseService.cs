using StudyFlow.Api.Dtos;

namespace StudyFlow.Api.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseResponse>> GetAllAsync();
    Task<CourseResponse?> GetByIdAsync(Guid id);
    Task<CourseResponse> CreateAsync(CreateCourseRequest request);
    Task<CourseResponse?> UpdateAsync(Guid id, UpdateCourseRequest request);
    Task<bool> DeleteAsync(Guid id);
}
