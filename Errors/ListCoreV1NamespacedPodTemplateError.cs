using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1NamespacedPodTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1NamespacedPodTemplateError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1NamespacedPodTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1NamespacedPodTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1NamespacedPodTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1NamespacedPodTemplateErrorResponse : IErrorResponse<ListCoreV1NamespacedPodTemplateError>
{
    public static ListCoreV1NamespacedPodTemplateErrorResponse Instance { get; } = new();

    private ListCoreV1NamespacedPodTemplateErrorResponse()
    {
    }

    public Task<ListCoreV1NamespacedPodTemplateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1NamespacedPodTemplateError.Create(response, ct);
}
