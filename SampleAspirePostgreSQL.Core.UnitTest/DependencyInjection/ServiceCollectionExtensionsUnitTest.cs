using SampleAspirePostgreSQL.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace SampleAspirePostgreSQL.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddSampleAspirePostgreSQLCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddSampleAspirePostgreSQLCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByIdRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
	}
}
