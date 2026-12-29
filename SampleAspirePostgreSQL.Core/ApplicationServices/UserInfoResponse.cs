using SampleAspirePostgreSQL.Core.Enums;

namespace SampleAspirePostgreSQL.Core.ApplicationServices;
public record UserInfoResponse(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
