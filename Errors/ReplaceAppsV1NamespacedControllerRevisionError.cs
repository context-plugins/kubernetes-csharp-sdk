using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceAppsV1NamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceAppsV1NamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceAppsV1NamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceAppsV1NamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceAppsV1NamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceAppsV1NamespacedControllerRevisionErrorResponse : IErrorResponse<ReplaceAppsV1NamespacedControllerRevisionError>
{
    public static ReplaceAppsV1NamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private ReplaceAppsV1NamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<ReplaceAppsV1NamespacedControllerRevisionError> Map(HttpResponseMessage response,
        CancellationToken ct) => ReplaceAppsV1NamespacedControllerRevisionError.Create(response, ct);
}
