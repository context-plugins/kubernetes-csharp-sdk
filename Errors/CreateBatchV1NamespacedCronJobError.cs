using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class CreateBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private CreateBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static CreateBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static CreateBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<CreateBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class CreateBatchV1NamespacedCronJobErrorResponse : IErrorResponse<CreateBatchV1NamespacedCronJobError>
{
    public static CreateBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private CreateBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<CreateBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        CreateBatchV1NamespacedCronJobError.Create(response, ct);
}
