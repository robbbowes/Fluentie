using Fluentie.Application.Database;
using Fluentie.Application.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Fluentie.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<ICourseRepository, CourseRepository>();
        services.AddSingleton<IChapterRepository, ChapterRepository>();
        return services;
    }

    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IDbConnectionFactory>(_ =>
            new NpgsqlConnectionFactory(connectionString));
        services.AddSingleton<DbInitialiser>();
        return services;
    }
}