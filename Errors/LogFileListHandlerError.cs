using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class LogFileListHandlerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private LogFileListHandlerError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static LogFileListHandlerError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static LogFileListHandlerError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<LogFileListHandlerError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class LogFileListHandlerErrorResponse : IErrorResponse<LogFileListHandlerError>
{
    public static LogFileListHandlerErrorResponse Instance { get; } = new();

    private LogFileListHandlerErrorResponse()
    {
    }

    public Task<LogFileListHandlerError> Map(HttpResponseMessage response, CancellationToken ct) =>
        LogFileListHandlerError.Create(response, ct);
}
