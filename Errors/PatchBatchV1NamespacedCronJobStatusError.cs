using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchBatchV1NamespacedCronJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchBatchV1NamespacedCronJobStatusError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchBatchV1NamespacedCronJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchBatchV1NamespacedCronJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchBatchV1NamespacedCronJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchBatchV1NamespacedCronJobStatusErrorResponse : IErrorResponse<PatchBatchV1NamespacedCronJobStatusError>
{
    public static PatchBatchV1NamespacedCronJobStatusErrorResponse Instance { get; } = new();

    private PatchBatchV1NamespacedCronJobStatusErrorResponse()
    {
    }

    public Task<PatchBatchV1NamespacedCronJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchBatchV1NamespacedCronJobStatusError.Create(response, ct);
}
