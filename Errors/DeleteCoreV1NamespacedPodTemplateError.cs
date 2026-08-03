using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class DeleteCoreV1NamespacedPodTemplateError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteCoreV1NamespacedPodTemplateError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteCoreV1NamespacedPodTemplateError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteCoreV1NamespacedPodTemplateError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<DeleteCoreV1NamespacedPodTemplateError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class DeleteCoreV1NamespacedPodTemplateErrorResponse : IErrorResponse<DeleteCoreV1NamespacedPodTemplateError>
{
    public static DeleteCoreV1NamespacedPodTemplateErrorResponse Instance { get; } = new();

    private DeleteCoreV1NamespacedPodTemplateErrorResponse()
    {
    }

    public Task<DeleteCoreV1NamespacedPodTemplateError> Map(HttpResponseMessage response, CancellationToken ct) =>
        DeleteCoreV1NamespacedPodTemplateError.Create(response, ct);
}
