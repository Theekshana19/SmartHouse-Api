namespace SmartHouse.Domain.Primitive.ApiResponse
{
    public class ApiResponse<T>
    {
        public ApiResponse()
        {

        }
        public ApiResponse(string message, T? data, int statusCode)
        {
            Message = message;
            Data = data;
            StatusCode = statusCode;
        }
        public int StatusCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }
    }
}
