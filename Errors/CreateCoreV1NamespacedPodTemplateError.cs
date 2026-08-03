using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateCoreV1NamespacedPodTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateCoreV1NamespacedPodTemplateError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateCoreV1NamespacedPodTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateCoreV1NamespacedPodTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateCoreV1NamespacedPodTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateCoreV1NamespacedPodTemplateErrorResponse : IErrorResponse<CreateCoreV1NamespacedPodTemplateError>
{
    public static CreateCoreV1NamespacedPodTemplateErrorResponse Instance { get; } = new();

    private CreateCoreV1NamespacedPodTemplateErrorResponse()
    {
    }

    public Task<CreateCoreV1NamespacedPodTemplateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateCoreV1NamespacedPodTemplateError.Create(response, ct);
}
