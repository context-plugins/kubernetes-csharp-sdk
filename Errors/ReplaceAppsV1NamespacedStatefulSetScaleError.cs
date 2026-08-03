using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedStatefulSetScaleError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedStatefulSetScaleError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedStatefulSetScaleError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedStatefulSetScaleError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedStatefulSetScaleError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedStatefulSetScaleErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedStatefulSetScaleError>
{
    public static ReplaceAppsV1NamespacedStatefulSetScaleErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedStatefulSetScaleErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedStatefulSetScaleError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceAppsV1NamespacedStatefulSetScaleError.Create(response, ct);
}
