using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedLimitRangeError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedLimitRangeError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedLimitRangeError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedLimitRangeError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedLimitRangeError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedLimitRangeErrorResponse : IErrorResponse<CreateCoreV1NamespacedLimitRangeError>
{
    public static CreateCoreV1NamespacedLimitRangeErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedLimitRangeErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedLimitRangeError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedLimitRangeError.Create(response, ct);
}
