using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceBatchV1NamespacedJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceBatchV1NamespacedJobStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceBatchV1NamespacedJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceBatchV1NamespacedJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceBatchV1NamespacedJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceBatchV1NamespacedJobStatusErrorResponse : IErrorResponse<ReplaceBatchV1NamespacedJobStatusError>
{
    public static ReplaceBatchV1NamespacedJobStatusErrorResponse Instance { get; } = new();

    private ReplaceBatchV1NamespacedJobStatusErrorResponse()
    {
    }

    public Task<ReplaceBatchV1NamespacedJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceBatchV1NamespacedJobStatusError.Create(response, ct);
}
