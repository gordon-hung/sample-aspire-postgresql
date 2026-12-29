using SampleAspirePostgreSQL.Core.Enums;

namespace SampleAspirePostgreSQL.RESTful.ViewModels;

public record UserInfoViewModel(
	string Id,
	string Username,
	UserState State,
	DateTimeOffset CreatedAt,
	DateTimeOffset UpdateAt);
