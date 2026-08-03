using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceBatchV1NamespacedCronJobStatusError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceBatchV1NamespacedCronJobStatusError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceBatchV1NamespacedCronJobStatusError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceBatchV1NamespacedCronJobStatusError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceBatchV1NamespacedCronJobStatusError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceBatchV1NamespacedCronJobStatusErrorResponse : IErrorResponse<ReplaceBatchV1NamespacedCronJobStatusError>
{
    public static ReplaceBatchV1NamespacedCronJobStatusErrorResponse Instance { get; } = new();

    private ReplaceBatchV1NamespacedCronJobStatusErrorResponse()
    {
    }

    public Task<ReplaceBatchV1NamespacedCronJobStatusError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceBatchV1NamespacedCronJobStatusError.Create(response, ct);
}
