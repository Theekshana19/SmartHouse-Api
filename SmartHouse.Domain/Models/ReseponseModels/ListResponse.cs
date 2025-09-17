using System.Net;

namespace SmartHouse.Domain.Models.ReseponseModels
{
    public class ListResponse<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public bool IsSuccess { get; set; }
        public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

        public ListResponse() { }

        public ListResponse(List<T> data, bool isSuccess, HttpStatusCode statusCode)
        {
            Data = data;
            IsSuccess = isSuccess;
            StatusCode = statusCode;
        }
    }
}
