using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1CollectionNamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1CollectionNamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1CollectionNamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1CollectionNamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1CollectionNamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1CollectionNamespacedControllerRevisionErrorResponse : IErrorResponse<DeleteAppsV1CollectionNamespacedControllerRevisionError>
{
    public static DeleteAppsV1CollectionNamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private DeleteAppsV1CollectionNamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<DeleteAppsV1CollectionNamespacedControllerRevisionError> Map(HttpResponseMessage response,
        CancellationToken ct) => DeleteAppsV1CollectionNamespacedControllerRevisionError.Create(response, ct);
}
