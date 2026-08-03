using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedPodTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedPodTemplateError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedPodTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedPodTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedPodTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedPodTemplateErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedPodTemplateError>
{
    public static ReplaceCoreV1NamespacedPodTemplateErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedPodTemplateErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedPodTemplateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedPodTemplateError.Create(response, ct);
}
