namespace Core.Application.Dtos
{
    public class ApiResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public int StatusCode { get; set; }

        public ApiResponse(bool isSuccess, string message, T data = default, int statusCode = 00)
        {
            IsSuccess = isSuccess;
            Message = message;
            Data = data;
            StatusCode = statusCode;
        }

        public static ApiResponse<T> Success(T data, string message = "Operation successful", int statusCode = 00)
        {
            return new ApiResponse<T>(true, message, data, statusCode);
        }

        public static ApiResponse<T> Failure(string message = "Operation failed", int statusCode = default!)
        {
            return new ApiResponse<T>(false, message, default!, statusCode);
        }
    }
}
