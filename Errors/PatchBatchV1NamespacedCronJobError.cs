using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchBatchV1NamespacedCronJobErrorResponse : IErrorResponse<PatchBatchV1NamespacedCronJobError>
{
    public static PatchBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private PatchBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<PatchBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchBatchV1NamespacedCronJobError.Create(response, ct);
}
