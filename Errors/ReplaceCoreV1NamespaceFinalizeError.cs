using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespaceFinalizeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespaceFinalizeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespaceFinalizeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespaceFinalizeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespaceFinalizeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespaceFinalizeErrorResponse : IErrorResponse<ReplaceCoreV1NamespaceFinalizeError>
{
    public static ReplaceCoreV1NamespaceFinalizeErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespaceFinalizeErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespaceFinalizeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespaceFinalizeError.Create(response, ct);
}
