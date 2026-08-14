namespace Zephyr.Auth.Example.CrossCuting.Wrappers;

public record Result<T>();
public sealed record Sucess<T>(T Value) : Result<T>;
public sealed record Failure<T>(Type entity, string ErrorMessage) : Result<T>;
public sealed record InternalError<T>(string ErrorMessage) : Result<T>;
public sealed record NotFound<T>(Type entity,  string? details, string error = "Not found") : Result<T>;