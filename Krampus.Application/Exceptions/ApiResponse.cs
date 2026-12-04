namespace Krampus.Application.Exceptions
{
    public interface IApiResponse
    {
        int Status { get; }
        string Message { get; }
    }

    public sealed record ApiResponse(int Status, string Message) : IApiResponse
    {
        public static ApiResponse Ok(string message = "OK") => new(200, message);
    }

    public sealed record ApiResponse<T>(int Status, string Message, T Data) : IApiResponse
    {
        public static ApiResponse<T> Ok(T data, string message = "OK") => new(200, message, data);
        public static ApiResponse<T> Created(T data, string message = "Created") => new(201, message, data);
    }
}
