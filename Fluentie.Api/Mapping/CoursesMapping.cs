using Fluentie.Application.Models;
using Fluentie.Contracts.Requests;
using Fluentie.Contracts.Responses;

namespace Fluentie.Api.Mapping;

public static class CoursesMapping
{
    public static CourseResponse MapToCourseResponse(this Course course)
    {
        return new CourseResponse
        {
            Id = course.Id,
            Language = course.Language,
            ChapterCount = course.Chapters.Count
        };
    }

    public static CoursesResponse MapToCoursesResponse(this IEnumerable<Course> courses)
    {
        return new CoursesResponse
        {
            Items = courses.Select(MapToCourseResponse)
        };
    }

    public static Course MapToCourse(this CourseRequest request)
    {
        return new Course
        {
            Id = Guid.NewGuid(),
            Language = request.Language,
            Chapters = []
        };
    }

}