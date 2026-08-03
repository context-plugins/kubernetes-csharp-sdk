using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedResourceQuotaError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedResourceQuotaError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedResourceQuotaError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedResourceQuotaError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedResourceQuotaError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedResourceQuotaErrorResponse : IErrorResponse<CreateCoreV1NamespacedResourceQuotaError>
{
    public static CreateCoreV1NamespacedResourceQuotaErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedResourceQuotaErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedResourceQuotaError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedResourceQuotaError.Create(response, ct);
}
