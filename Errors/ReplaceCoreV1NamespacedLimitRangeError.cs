using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedLimitRangeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedLimitRangeErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedLimitRangeError>
{
    public static ReplaceCoreV1NamespacedLimitRangeErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedLimitRangeErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedLimitRangeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedLimitRangeError.Create(response, ct);
}
