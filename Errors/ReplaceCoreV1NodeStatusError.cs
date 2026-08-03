using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NodeStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NodeStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NodeStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NodeStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NodeStatusError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NodeStatusErrorResponse : IErrorResponse<ReplaceCoreV1NodeStatusError>
{
    public static ReplaceCoreV1NodeStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NodeStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NodeStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NodeStatusError.Create(response, ct);
}
