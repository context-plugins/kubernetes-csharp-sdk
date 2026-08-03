using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchBatchV1NamespacedJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchBatchV1NamespacedJobStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchBatchV1NamespacedJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchBatchV1NamespacedJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchBatchV1NamespacedJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchBatchV1NamespacedJobStatusErrorResponse : IErrorResponse<PatchBatchV1NamespacedJobStatusError>
{
    public static PatchBatchV1NamespacedJobStatusErrorResponse Instance { get; } = new();

    private PatchBatchV1NamespacedJobStatusErrorResponse()
    {
    }

    public Task<PatchBatchV1NamespacedJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchBatchV1NamespacedJobStatusError.Create(response, ct);
}
