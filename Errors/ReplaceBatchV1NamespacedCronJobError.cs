using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceBatchV1NamespacedCronJobError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceBatchV1NamespacedCronJobError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceBatchV1NamespacedCronJobError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceBatchV1NamespacedCronJobError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceBatchV1NamespacedCronJobError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceBatchV1NamespacedCronJobErrorResponse : IErrorResponse<ReplaceBatchV1NamespacedCronJobError>
{
    public static ReplaceBatchV1NamespacedCronJobErrorResponse Instance { get; } = new();

    private ReplaceBatchV1NamespacedCronJobErrorResponse()
    {
    }

    public Task<ReplaceBatchV1NamespacedCronJobError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceBatchV1NamespacedCronJobError.Create(response, ct);
}
