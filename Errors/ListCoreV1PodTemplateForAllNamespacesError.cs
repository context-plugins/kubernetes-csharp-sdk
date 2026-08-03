using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ListCoreV1PodTemplateForAllNamespacesError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ListCoreV1PodTemplateForAllNamespacesError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ListCoreV1PodTemplateForAllNamespacesError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ListCoreV1PodTemplateForAllNamespacesError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ListCoreV1PodTemplateForAllNamespacesError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ListCoreV1PodTemplateForAllNamespacesErrorResponse : IErrorResponse<ListCoreV1PodTemplateForAllNamespacesError>
{
    public static ListCoreV1PodTemplateForAllNamespacesErrorResponse Instance { get; } = new();

    private ListCoreV1PodTemplateForAllNamespacesErrorResponse()
    {
    }

    public Task<ListCoreV1PodTemplateForAllNamespacesError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ListCoreV1PodTemplateForAllNamespacesError.Create(response, ct);
}
