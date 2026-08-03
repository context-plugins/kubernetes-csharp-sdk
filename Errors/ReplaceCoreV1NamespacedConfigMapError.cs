using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceCoreV1NamespacedConfigMapError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceCoreV1NamespacedConfigMapError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceCoreV1NamespacedConfigMapError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceCoreV1NamespacedConfigMapError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceCoreV1NamespacedConfigMapError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceCoreV1NamespacedConfigMapErrorResponse : IErrorResponse<ReplaceCoreV1NamespacedConfigMapError>
{
    public static ReplaceCoreV1NamespacedConfigMapErrorResponse Instance { get; } = new();

    private ReplaceCoreV1NamespacedConfigMapErrorResponse()
    {
    }

    public Task<ReplaceCoreV1NamespacedConfigMapError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceCoreV1NamespacedConfigMapError.Create(response, ct);
}
