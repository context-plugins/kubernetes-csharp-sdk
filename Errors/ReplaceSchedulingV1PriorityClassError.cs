using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Kubernetes.Core.ErrorResponse;
using Kubernetes.Core.Models;

namespace Kubernetes.Errors;

public sealed class ReplaceSchedulingV1PriorityClassError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private ReplaceSchedulingV1PriorityClassError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static ReplaceSchedulingV1PriorityClassError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static ReplaceSchedulingV1PriorityClassError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent(out RawError value) => _noContentValue.TryGetValue(out value);

    internal static Task<ReplaceSchedulingV1PriorityClassError> Create(HttpResponseMessage response,
        CancellationToken ct) =>
        (int)response.StatusCode switch
        {
            401 => FromRawBody(response, ct).As(AsNoContent),
            _ => FromRawBody(response, ct).As(AsFallback)
        };
}

internal sealed class ReplaceSchedulingV1PriorityClassErrorResponse : IErrorResponse<ReplaceSchedulingV1PriorityClassError>
{
    public static ReplaceSchedulingV1PriorityClassErrorResponse Instance { get; } = new();

    private ReplaceSchedulingV1PriorityClassErrorResponse()
    {
    }

    public Task<ReplaceSchedulingV1PriorityClassError> Map(HttpResponseMessage response, CancellationToken ct) =>
        ReplaceSchedulingV1PriorityClassError.Create(response, ct);
}
