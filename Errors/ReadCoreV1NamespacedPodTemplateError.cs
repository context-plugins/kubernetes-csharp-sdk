using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadCoreV1NamespacedPodTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadCoreV1NamespacedPodTemplateError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadCoreV1NamespacedPodTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadCoreV1NamespacedPodTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadCoreV1NamespacedPodTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadCoreV1NamespacedPodTemplateErrorResponse : IErrorResponse<ReadCoreV1NamespacedPodTemplateError>
{
    public static ReadCoreV1NamespacedPodTemplateErrorResponse Instance { get; } = new();

    private ReadCoreV1NamespacedPodTemplateErrorResponse()
    {
    }

    public Task<ReadCoreV1NamespacedPodTemplateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadCoreV1NamespacedPodTemplateError.Create(response, ct);
}
