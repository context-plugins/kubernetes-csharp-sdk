using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class LogFileHandlerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private LogFileHandlerError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static LogFileHandlerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static LogFileHandlerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<LogFileHandlerError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class LogFileHandlerErrorResponse : IErrorResponse<LogFileHandlerError>
{
    public static LogFileHandlerErrorResponse Instance { get; } = new();

    private LogFileHandlerErrorResponse()
    {
    }

    public Task<LogFileHandlerError> Map(HttpResponseMessage response, CancellationToken ct) =>
        LogFileHandlerError.Create(response, ct);
}
