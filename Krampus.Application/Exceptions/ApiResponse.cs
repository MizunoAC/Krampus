namespace Krampus.Application.Exceptions
{
    public interface IApiResponse
    {
        int Status { get; }
        string Message { get; }
        object? Payload { get; }  
    }

    public sealed record ApiResponse(int Status, string Message) : IApiResponse
    {
        object? IApiResponse.Payload => null;

        public static ApiResponse Ok(string message = "OK") => new(200, message);
        public static ApiResponse BadRequest(string message) => new(400, message);
        public static ApiResponse Unauthorized(string message = "Unauthorized.") => new(401, message);
        public static ApiResponse NotFound(string message) => new(404, message);
        public static ApiResponse Conflict(string message) => new(409, message);
    }

    public sealed record ApiResponse<T>(int Status, string Message, T? Data = default) : IApiResponse
    {
        object? IApiResponse.Payload => Data;

        public static ApiResponse<T> Ok(T data, string message = "OK") => new(200, message, data);
        public static ApiResponse<T> Created(T data, string message = "Created") => new(201, message, data);
        public static ApiResponse<T> BadRequest(string message) => new(400, message);
        public static ApiResponse<T> Unauthorized(string message = "Unauthorized.") => new(401, message);
        public static ApiResponse<T> NotFound(string message) => new(404, message);
        public static ApiResponse<T> Conflict(string message) => new(409, message);
    }
}