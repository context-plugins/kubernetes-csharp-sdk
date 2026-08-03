using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedServiceStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedServiceStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedServiceStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedServiceStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedServiceStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedServiceStatusErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedServiceStatusError>
{
    public static ReplaceCoreV1NamespacedServiceStatusErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedServiceStatusErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedServiceStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedServiceStatusError.Create(response, ct);
}
