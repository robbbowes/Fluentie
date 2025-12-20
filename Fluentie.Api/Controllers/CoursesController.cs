using Fluentie.Api.Mapping;
using Fluentie.Application.Repositories;
using Fluentie.Contracts.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Fluentie.Api.Controllers;

public class CoursesController(ICourseRepository courseRepository) : ControllerBase
{
    private readonly ICourseRepository _courseRepository = courseRepository;

    [HttpPost(ApiEndpoints.Courses.Create)]
    public async Task<IActionResult> Create([FromBody] CourseRequest request,
        CancellationToken cancellationToken)
    {
        var course = request.MapToCourse();
        await _courseRepository.CreateAsync(course, cancellationToken);
        
        var courseResponse = course.MapToCourseResponse();
        return CreatedAtAction(nameof(Get), new { id = course.Id }, courseResponse);
    }
    
    [HttpGet(ApiEndpoints.Courses.GetAll)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var courses = await _courseRepository.GetAllAsync(cancellationToken);

        var moviesResponse = courses.MapToCoursesResponse();

        return Ok(moviesResponse);
    }
    
    [HttpGet(ApiEndpoints.Courses.Get)]
    public async Task<IActionResult> Get([FromRoute] Guid id)
    {
        var course = await _courseRepository.GetByIdAsync(id);

        if (course is null)
        {
            return NotFound();
        }

        var response = course.MapToCourseResponse();
        return Ok(response);
    }
}