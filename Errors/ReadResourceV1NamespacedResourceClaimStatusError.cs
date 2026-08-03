using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadResourceV1NamespacedResourceClaimStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadResourceV1NamespacedResourceClaimStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadResourceV1NamespacedResourceClaimStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadResourceV1NamespacedResourceClaimStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadResourceV1NamespacedResourceClaimStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadResourceV1NamespacedResourceClaimStatusErrorResponse : IErrorResponse<ReadResourceV1NamespacedResourceClaimStatusError>
{
    public static ReadResourceV1NamespacedResourceClaimStatusErrorResponse Instance { get; } = new();

    private ReadResourceV1NamespacedResourceClaimStatusErrorResponse()
    {
    }

    public Task<ReadResourceV1NamespacedResourceClaimStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReadResourceV1NamespacedResourceClaimStatusError.Create(response, ct);
}
