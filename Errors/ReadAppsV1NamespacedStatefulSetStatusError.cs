using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedStatefulSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedStatefulSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedStatefulSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedStatefulSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedStatefulSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedStatefulSetStatusErrorResponse : IErrorResponse<ReadAppsV1NamespacedStatefulSetStatusError>
{
    public static ReadAppsV1NamespacedStatefulSetStatusErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedStatefulSetStatusErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedStatefulSetStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedStatefulSetStatusError.Create(response, ct);
}
