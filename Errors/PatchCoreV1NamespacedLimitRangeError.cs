using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchCoreV1NamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchCoreV1NamespacedLimitRangeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchCoreV1NamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchCoreV1NamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchCoreV1NamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchCoreV1NamespacedLimitRangeErrorResponse : IErrorResponse<PatchCoreV1NamespacedLimitRangeError>
{
    public static PatchCoreV1NamespacedLimitRangeErrorResponse Instance { get; } = new();

    private PatchCoreV1NamespacedLimitRangeErrorResponse()
    {
    }

    public Task<PatchCoreV1NamespacedLimitRangeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchCoreV1NamespacedLimitRangeError.Create(response, ct);
}
