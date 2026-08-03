using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedResourceQuotaStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedResourceQuotaStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedResourceQuotaStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedResourceQuotaStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedResourceQuotaStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedResourceQuotaStatusErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedResourceQuotaStatusError>
{
    public static ReplaceCoreV1NamespacedResourceQuotaStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedResourceQuotaStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedResourceQuotaStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceCoreV1NamespacedResourceQuotaStatusError.Create(response, ct);
}
