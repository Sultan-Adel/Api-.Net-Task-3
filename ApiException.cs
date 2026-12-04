using System.Net;

namespace TaskManagement.Web.Services;

/// <summary>Thrown by the API client when an endpoint returns a non-success status code.</summary>
public class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public IReadOnlyList<string> Errors { get; }

    public ApiException(HttpStatusCode statusCode, IEnumerable<string> errors)
        : base(string.Join(" ", errors))
    {
        StatusCode = statusCode;
        Errors = errors.ToList();
    }
}
