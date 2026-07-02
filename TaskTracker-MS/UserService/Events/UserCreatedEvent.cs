namespace UserService.Events;

public record UserCreatedEvent(
    Guid UserId,
    string Name,
    string Email,
    DateTime CreatedAtUtc
);