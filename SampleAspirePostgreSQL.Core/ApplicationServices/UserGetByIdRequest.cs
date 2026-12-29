using MediatR;

namespace SampleAspirePostgreSQL.Core.ApplicationServices;
public record UserGetByIdRequest(
	string Id):IRequest<UserInfoResponse?>;
