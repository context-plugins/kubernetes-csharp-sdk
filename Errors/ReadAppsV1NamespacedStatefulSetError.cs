using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedStatefulSetError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedStatefulSetError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedStatefulSetError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedStatefulSetError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedStatefulSetError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedStatefulSetErrorResponse : IErrorResponse<ReadAppsV1NamespacedStatefulSetError>
{
    public static ReadAppsV1NamespacedStatefulSetErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedStatefulSetErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedStatefulSetError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedStatefulSetError.Create(response, ct);
}
