namespace StoreApi.Shared.Http;

/// <summary>
/// RFC 9457 problem responses for expected business errors. The human-readable message goes in
/// "detail"; "title", "type", "status" and "traceId" are filled in by the ProblemDetails service.
/// </summary>
public static class ApiProblem
{
    public static IResult BadRequest(string detail) => Problem(detail, StatusCodes.Status400BadRequest);

    public static IResult Unauthorized(string detail) => Problem(detail, StatusCodes.Status401Unauthorized);

    public static IResult NotFound(string detail) => Problem(detail, StatusCodes.Status404NotFound);

    public static IResult Conflict(string detail) => Problem(detail, StatusCodes.Status409Conflict);

    private static IResult Problem(string detail, int statusCode) =>
        Results.Problem(detail: detail, statusCode: statusCode);
}
