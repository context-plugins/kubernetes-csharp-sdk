using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedServiceAccountError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedServiceAccountError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedServiceAccountError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedServiceAccountError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedServiceAccountError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedServiceAccountErrorResponse : IErrorResponse<ReadCoreV1NamespacedServiceAccountError>
{
    public static ReadCoreV1NamespacedServiceAccountErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedServiceAccountErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedServiceAccountError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedServiceAccountError.Create(response, ct);
}
