using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateErrorResponse : IErrorResponse<DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError>
{
    public static DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateErrorResponse Instance { get; } = new();

    private DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateErrorResponse()
    {
    }

    public Task<DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError> Map(HttpResponseMessage response,
        CancellationToken ct) =>
        DeleteCoordinationV1Beta1CollectionNamespacedLeaseCandidateError.Create(response, ct);
}
