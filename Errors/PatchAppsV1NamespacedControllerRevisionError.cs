using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchAppsV1NamespacedControllerRevisionError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchAppsV1NamespacedControllerRevisionError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchAppsV1NamespacedControllerRevisionError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchAppsV1NamespacedControllerRevisionError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchAppsV1NamespacedControllerRevisionError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchAppsV1NamespacedControllerRevisionErrorResponse : IErrorResponse<PatchAppsV1NamespacedControllerRevisionError>
{
    public static PatchAppsV1NamespacedControllerRevisionErrorResponse Instance { get; } = new();

    private PatchAppsV1NamespacedControllerRevisionErrorResponse()
    {
    }

    public Task<PatchAppsV1NamespacedControllerRevisionError> Map(HttpResponseMessage response,
        CancellationToken ct) => PatchAppsV1NamespacedControllerRevisionError.Create(response, ct);
}
