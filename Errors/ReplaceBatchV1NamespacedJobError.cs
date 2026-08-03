using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceBatchV1NamespacedJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceBatchV1NamespacedJobErrorResponse : IErrorResponse<ReplaceBatchV1NamespacedJobError>
{
    public static ReplaceBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private ReplaceBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<ReplaceBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceBatchV1NamespacedJobError.Create(response, ct);
}
