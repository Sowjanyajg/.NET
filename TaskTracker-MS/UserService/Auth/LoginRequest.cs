namespace UserService.Auth;

public record LoginRequest(
    string Username,
    string Password
);