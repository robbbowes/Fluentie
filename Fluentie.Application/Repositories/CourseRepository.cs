using Dapper;
using Fluentie.Application.Database;
using Fluentie.Application.Models;

namespace Fluentie.Application.Repositories;

public sealed class CourseRepository(IDbConnectionFactory connectionFactory) : ICourseRepository
{
    public async Task<bool> CreateAsync(
        Course course,
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        var rowsAffected = await connection.ExecuteAsync(
            """
            insert into courses (id, language)
            values (@Id, @Language)
            """,
            new
            {
                course.Id,
                course.Language
            });

        return rowsAffected == 1;
    }

    public async Task<Course?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<Course>(
            """
            select id, language
            from courses
            where id = @Id
            """,
            new { Id = id });
    }

    public async Task<IEnumerable<Course>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.QueryAsync<Course>(
            """
            select id, language
            from courses
            order by language
            """);
    }

    public async Task<bool> UpdateAsync(
        Course course,
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        var rowsAffected = await connection.ExecuteAsync(
            """
            update courses
            set language = @Language
            where id = @Id
            """,
            new
            {
                course.Id,
                course.Language
            });

        return rowsAffected == 1;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        var rowsAffected = await connection.ExecuteAsync(
            """
            delete from courses
            where id = @Id
            """,
            new { Id = id });

        return rowsAffected == 1;
    }

    public async Task<bool> ExistsByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(
            """
            select exists (
                select 1
                from courses
                where id = @Id
            )
            """,
            new { Id = id });
    }
}
