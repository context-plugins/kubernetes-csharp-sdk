using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedLimitRangeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedLimitRangeErrorResponse : IErrorResponse<ReadCoreV1NamespacedLimitRangeError>
{
    public static ReadCoreV1NamespacedLimitRangeErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedLimitRangeErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedLimitRangeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedLimitRangeError.Create(response, ct);
}
