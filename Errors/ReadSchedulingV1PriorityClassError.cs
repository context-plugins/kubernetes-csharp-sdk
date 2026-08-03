using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReadSchedulingV1PriorityClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReadSchedulingV1PriorityClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReadSchedulingV1PriorityClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReadSchedulingV1PriorityClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReadSchedulingV1PriorityClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReadSchedulingV1PriorityClassErrorResponse : IErrorResponse<ReadSchedulingV1PriorityClassError>
{
    public static ReadSchedulingV1PriorityClassErrorResponse Instance { get; } = new();

    private ReadSchedulingV1PriorityClassErrorResponse()
    {
    }

    public Task<ReadSchedulingV1PriorityClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReadSchedulingV1PriorityClassError.Create(response, ct);
}
