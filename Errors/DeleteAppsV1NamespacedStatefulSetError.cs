using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteAppsV1NamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAppsV1NamespacedStatefulSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAppsV1NamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAppsV1NamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteAppsV1NamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteAppsV1NamespacedStatefulSetErrorResponse : IErrorResponse<DeleteAppsV1NamespacedStatefulSetError>
{
    public static DeleteAppsV1NamespacedStatefulSetErrorResponse Instance { get; } = new();

    private DeleteAppsV1NamespacedStatefulSetErrorResponse()
    {
    }

    public Task<DeleteAppsV1NamespacedStatefulSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteAppsV1NamespacedStatefulSetError.Create(response, ct);
}
