using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateBatchV1NamespacedJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateBatchV1NamespacedJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateBatchV1NamespacedJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateBatchV1NamespacedJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateBatchV1NamespacedJobError> Create(HttpResponseMessage response, CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateBatchV1NamespacedJobErrorResponse : IErrorResponse<CreateBatchV1NamespacedJobError>
{
    public static CreateBatchV1NamespacedJobErrorResponse Instance { get; } = new();

    private CreateBatchV1NamespacedJobErrorResponse()
    {
    }

    public Task<CreateBatchV1NamespacedJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateBatchV1NamespacedJobError.Create(response, ct);
}
