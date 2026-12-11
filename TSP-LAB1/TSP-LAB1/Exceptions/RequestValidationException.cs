namespace TSP_LAB1.Exceptions;

public sealed class RequestValidationException(
    IDictionary<string, string[]> errors)
    : Exception("Request validation failed.")
{
    public IDictionary<string, string[]> Errors { get; } = errors;
}