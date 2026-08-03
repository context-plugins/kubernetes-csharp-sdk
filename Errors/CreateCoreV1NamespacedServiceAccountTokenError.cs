using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedServiceAccountTokenError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedServiceAccountTokenError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedServiceAccountTokenError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedServiceAccountTokenError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedServiceAccountTokenError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedServiceAccountTokenErrorResponse : IErrorResponse<CreateCoreV1NamespacedServiceAccountTokenError>
{
    public static CreateCoreV1NamespacedServiceAccountTokenErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedServiceAccountTokenErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedServiceAccountTokenError> Map(HttpResponseMessage response,
        CancellationToken ct) => CreateCoreV1NamespacedServiceAccountTokenError.Create(response, ct);
}
