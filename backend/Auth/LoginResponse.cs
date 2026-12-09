namespace backend.Auth;

public sealed record LoginResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAtUtc,
    LoginUserResponse User);

public sealed record LoginUserResponse(int Id, string Login, string FullName, string Role);
