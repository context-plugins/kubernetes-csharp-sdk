using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedResourceQuotaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedResourceQuotaError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedResourceQuotaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedResourceQuotaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedResourceQuotaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedResourceQuotaErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedResourceQuotaError>
{
    public static ReplaceCoreV1NamespacedResourceQuotaErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedResourceQuotaErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedResourceQuotaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedResourceQuotaError.Create(response, ct);
}
