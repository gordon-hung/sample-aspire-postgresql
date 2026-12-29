using SampleAspirePostgreSQL.Core;
using SampleAspirePostgreSQL.Repositories;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddSampleAspirePostgreSQLRepository(
		this IServiceCollection services)
		=> services
		.AddSingleton(TimeProvider.System)
		.AddScoped<IUserIdGenerator, UserIdGenerator>()
		.AddScoped<IPasswordHasher, PasswordHasher>()
		.AddTransient<IUserRepository, UserRepository>();
}
