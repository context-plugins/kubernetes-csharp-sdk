using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class PatchBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private PatchBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static PatchBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static PatchBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<PatchBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class PatchBatchV1NamespacedJobErrorResponse : IErrorResponse<PatchBatchV1NamespacedJobError>
{
    public static PatchBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private PatchBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<PatchBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        PatchBatchV1NamespacedJobError.Create(response, ct);
}
