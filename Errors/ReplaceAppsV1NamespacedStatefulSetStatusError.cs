using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedStatefulSetStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedStatefulSetStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedStatefulSetStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedStatefulSetStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedStatefulSetStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedStatefulSetStatusErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedStatefulSetStatusError>
{
    public static ReplaceAppsV1NamespacedStatefulSetStatusErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedStatefulSetStatusErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedStatefulSetStatusError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceAppsV1NamespacedStatefulSetStatusError.Create(response, ct);
}
