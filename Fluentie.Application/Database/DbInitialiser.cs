using Dapper;

namespace Fluentie.Application.Database;

public class DbInitialiser(IDbConnectionFactory dbConnectionFactory)
{
    private readonly IDbConnectionFactory _dbConnectionFactory = dbConnectionFactory;

    public async Task InitialiseAsync()
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        await connection.ExecuteAsync(
            """
            create table if not exists courses (
                id uuid primary key,
                language text not null
            );
            """
        );
        
        await connection.ExecuteAsync(
            """
            create table if not exists chapters (
                id uuid primary key,
                course_id uuid not null,
                audio_file_path text not null,
                constraint fk_chapters_courses
                    foreign key (course_id)
                    references courses (id)
                    on delete cascade
            );
            """
        );

        await connection.ExecuteAsync(
            """
            create table if not exists sentences (
                id uuid primary key,
                chapter_id uuid not null,
                text text not null,
                marked_for_review boolean not null default false,
                constraint fk_sentences_chapters
                    foreign key (chapter_id)
                    references chapters (id)
                    on delete cascade
            );
            """
        );
    }
}