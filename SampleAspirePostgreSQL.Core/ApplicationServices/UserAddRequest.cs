using MediatR;

namespace SampleAspirePostgreSQL.Core.ApplicationServices;
public record UserAddRequest(
	string Username,
	string Password) : IRequest<string>;
