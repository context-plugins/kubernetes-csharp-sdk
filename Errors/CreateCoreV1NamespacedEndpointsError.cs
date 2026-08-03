using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedEndpointsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedEndpointsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedEndpointsError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedEndpointsError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedEndpointsError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedEndpointsErrorResponse : IErrorResponse<CreateCoreV1NamespacedEndpointsError>
{
    public static CreateCoreV1NamespacedEndpointsErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedEndpointsErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedEndpointsError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedEndpointsError.Create(response, ct);
}
