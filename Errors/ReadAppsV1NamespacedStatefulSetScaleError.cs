using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadAppsV1NamespacedStatefulSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadAppsV1NamespacedStatefulSetScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadAppsV1NamespacedStatefulSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadAppsV1NamespacedStatefulSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadAppsV1NamespacedStatefulSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadAppsV1NamespacedStatefulSetScaleErrorResponse : IErrorResponse<ReadAppsV1NamespacedStatefulSetScaleError>
{
    public static ReadAppsV1NamespacedStatefulSetScaleErrorResponse Instance { get; } = new();

    private ReadAppsV1NamespacedStatefulSetScaleErrorResponse()
    {
    }

    public Task<ReadAppsV1NamespacedStatefulSetScaleError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadAppsV1NamespacedStatefulSetScaleError.Create(response, ct);
}
