using Microsoft.EntityFrameworkCore;
using StudyFlow.Api.Data;
using StudyFlow.Api.Dtos;
using StudyFlow.Api.Entities;

namespace StudyFlow.Api.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CourseResponse>> GetAllAsync()
    {
        var courses = await _context.Courses
            .AsNoTracking()
            .Select(c => new CourseResponse
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                CreatedAt = c.CreatedAt,
                LessonCount = c.Lessons.Count
            })
            .ToListAsync();

        // SQLite não suporta ORDER BY com DateTimeOffset — ordenação em memória
        return courses.OrderByDescending(c => c.CreatedAt).ToList();
    }

    public async Task<CourseResponse?> GetByIdAsync(Guid id)
    {
        var course = await _context.Courses
            .AsNoTracking()
            .Include(c => c.Lessons)
            .FirstOrDefaultAsync(c => c.Id == id);

        return course is null ? null : ToResponse(course);
    }

    public async Task<CourseResponse> CreateAsync(CreateCourseRequest request)
    {
        // TODO 1: Criar a entidade Course a partir do DTO
        // TODO 2: Adicionar a entidade ao DbContext
        // TODO 3: Salvar as alterações no banco
        // TODO 4: Converter a entidade para DTO de resposta

        await Task.CompletedTask;
        throw new NotImplementedException("Método será implementado durante a aula.");
    }

    public async Task<CourseResponse?> UpdateAsync(Guid id, UpdateCourseRequest request)
    {
        var course = await _context.Courses
            .Include(c => c.Lessons)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course is null)
        {
            return null;
        }

        course.Title = request.Title.Trim();
        course.Description = request.Description?.Trim();

        await _context.SaveChangesAsync();

        return ToResponse(course);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course is null)
        {
            return false;
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return true;
    }

    private static CourseResponse ToResponse(Course course)
    {
        return new CourseResponse
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            CreatedAt = course.CreatedAt,
            LessonCount = course.Lessons?.Count ?? 0
        };
    }
}
