using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteResourceV1Beta1NamespacedResourceClaimError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteResourceV1Beta1NamespacedResourceClaimError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteResourceV1Beta1NamespacedResourceClaimError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteResourceV1Beta1NamespacedResourceClaimError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteResourceV1Beta1NamespacedResourceClaimError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteResourceV1Beta1NamespacedResourceClaimErrorResponse : IErrorResponse<DeleteResourceV1Beta1NamespacedResourceClaimError>
{
    public static DeleteResourceV1Beta1NamespacedResourceClaimErrorResponse Instance { get; } = new();

    private DeleteResourceV1Beta1NamespacedResourceClaimErrorResponse()
    {
    }

    public Task<DeleteResourceV1Beta1NamespacedResourceClaimError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteResourceV1Beta1NamespacedResourceClaimError.Create(response, ct);
}
