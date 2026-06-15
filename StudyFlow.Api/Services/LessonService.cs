using Microsoft.EntityFrameworkCore;
using StudyFlow.Api.Data;
using StudyFlow.Api.Dtos;
using StudyFlow.Api.Entities;

namespace StudyFlow.Api.Services;

public class LessonService : ILessonService
{
    private readonly AppDbContext _context;

    public LessonService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LessonResponse>?> GetByCourseIdAsync(Guid courseId)
    {
        var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);

        if (!courseExists)
        {
            return null;
        }

        var lessons = await _context.Lessons
            .AsNoTracking()
            .Where(l => l.CourseId == courseId)
            .Select(l => new LessonResponse
            {
                Id = l.Id,
                CourseId = l.CourseId,
                Title = l.Title,
                Description = l.Description,
                IsCompleted = l.IsCompleted,
                CreatedAt = l.CreatedAt,
                CompletedAt = l.CompletedAt
            })
            .ToListAsync();

        return lessons.OrderBy(l => l.CreatedAt).ToList();
    }

    public async Task<LessonResponse?> CreateAsync(Guid courseId, CreateLessonRequest request)
    {
        var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);

        if (!courseExists)
        {
            return null;
        }

        var lesson = new Lesson
        {
            Id = Guid.NewGuid(),
            CourseId = courseId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            IsCompleted = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _context.Lessons.Add(lesson);
        await _context.SaveChangesAsync();

        return ToResponse(lesson);
    }

    public async Task<LessonResponse?> CompleteAsync(Guid courseId, Guid lessonId)
    {
        var lesson = await _context.Lessons
            .FirstOrDefaultAsync(l => l.CourseId == courseId && l.Id == lessonId);

        if (lesson is null)
        {
            return null;
        }

        if (!lesson.IsCompleted)
        {
            lesson.IsCompleted = true;
            lesson.CompletedAt = DateTimeOffset.UtcNow;
            await _context.SaveChangesAsync();
        }

        return ToResponse(lesson);
    }

    private static LessonResponse ToResponse(Lesson lesson)
    {
        return new LessonResponse
        {
            Id = lesson.Id,
            CourseId = lesson.CourseId,
            Title = lesson.Title,
            Description = lesson.Description,
            IsCompleted = lesson.IsCompleted,
            CreatedAt = lesson.CreatedAt,
            CompletedAt = lesson.CompletedAt
        };
    }
}
