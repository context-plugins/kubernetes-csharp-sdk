using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedConfigMapError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedConfigMapError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedConfigMapError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedConfigMapError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedConfigMapError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedConfigMapErrorResponse : IErrorResponse<CreateCoreV1NamespacedConfigMapError>
{
    public static CreateCoreV1NamespacedConfigMapErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedConfigMapErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedConfigMapError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedConfigMapError.Create(response, ct);
}
